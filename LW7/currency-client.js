const axios = require('axios');

class CurrencyClient {
    constructor(baseURL = 'http://localhost:8080') {
        this.baseURL = baseURL;
    }

    async getAllRates() {
        try {
            const response = await axios.get(`${this.baseURL}/api/rates`);
            return response.data;
        } catch (error) {
            console.error('Error fetching all rates:', error.message);
            throw error;
        }
    }

    async getCurrencyRates(currency) {
        try {
            const response = await axios.get(`${this.baseURL}/api/rates/${currency.toLowerCase()}`);
            return response.data;
        } catch (error) {
            console.error(`Error fetching ${currency} rates:`, error.message);
            throw error;
        }
    }

    async convertCurrency(from, to, amount) {
        try {
            const response = await axios.get(`${this.baseURL}/api/convert`, {
                params: { from, to, amount }
            });
            return response.data;
        } catch (error) {
            console.error('Error converting currency:', error.message);
            throw error;
        }
    }

    async printAllRates() {
        const data = await this.getAllRates();
        console.log('\n=== ВСЕ КУРСЫ ВАЛЮТ ===');
        console.log(`Базовая валюта: ${data.base}`);
        console.log(`Дата: ${data.date}`);
        console.log('\nКурсы:');
        for (const [currency, rate] of Object.entries(data.rates)) {
            console.log(`  ${currency}: ${rate}`);
        }
    }

    async printCurrencyRates(currency) {
        const data = await this.getCurrencyRates(currency);
        console.log(`\n=== КУРСЫ ${currency.toUpperCase()} ===`);
        console.log(`Время: ${data.timestamp}`);
        for (const [targetCurrency, rate] of Object.entries(data.rates)) {
            console.log(`  1 ${currency} = ${rate} ${targetCurrency}`);
        }
    }

    async printConversion(from, to, amount) {
        const data = await this.convertCurrency(from, to, amount);
        console.log(`\n=== КОНВЕРТАЦИЯ ===`);
        console.log(`${amount} ${from} = ${data.result} ${to}`);
        console.log(`Курс: 1 ${from} = ${data.rate} ${to}`);
    }
}

async function demonstrate() {
    const client = new CurrencyClient();

    try {
        await client.printAllRates();

        await client.printCurrencyRates('usd');
        await client.printCurrencyRates('eur');

        await client.printConversion('USD', 'EUR', 100);
        await client.printConversion('EUR', 'GBP', 50);
        await client.printConversion('USD', 'JPY', 25);

    } catch (error) {
        console.error('Demonstration failed:', error.message);
    }
}

module.exports = CurrencyClient;

if (require.main === module) {
    demonstrate();
}