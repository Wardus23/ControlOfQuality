const axios = require('axios');

async function testCurrencyAPI() {
    const baseURL = 'http://localhost:8080';
    
    console.log('Testing Currency API Mock...\n');

    try {
        console.log('1. Testing GET /api/rates');
        const response1 = await axios.get(`${baseURL}/api/rates`);
        console.log('✅ Status:', response1.status);
        console.log('✅ Data:', JSON.stringify(response1.data, null, 2));
        console.log('');
    } catch (error) {
        console.log('❌ Error:', error.message);
    }

    try {
        console.log('2. Testing GET /api/rates/usd');
        const response2 = await axios.get(`${baseURL}/api/rates/usd`);
        console.log('✅ Status:', response2.status);
        console.log('✅ USD to EUR:', response2.data.rates.EUR);
        console.log('');
    } catch (error) {
        console.log('❌ Error:', error.message);
    }

    try {
        console.log('3. Testing GET /api/convert');
        const response3 = await axios.get(`${baseURL}/api/convert`, {
            params: {
                from: 'USD',
                to: 'EUR',
                amount: 100
            }
        });
        console.log('✅ Status:', response3.status);
        console.log('✅ Conversion result:', response3.data.result);
        console.log('✅ Rate used:', response3.data.rate);
        console.log('');
    } catch (error) {
        console.log('❌ Error:', error.message);
    }

    try {
        console.log('4. Testing invalid endpoint');
        await axios.get(`${baseURL}/api/invalid`);
    } catch (error) {
        console.log('✅ Expected error for invalid endpoint:', error.response?.status);
    }
}

testCurrencyAPI();