const axios = require('axios');

const imposterConfig = {
    port: 8080,
    protocol: 'http',
    name: 'Currency API Mock',
    stubs: [{
        predicates: [{
            equals: {
                method: 'GET',
                path: '/api/rates'
            }
        }],
        responses: [{
            is: {
                statusCode: 200,
                headers: {
                    'Content-Type': 'application/json'
                },
                body: {
                    success: true,
                    base: "USD",
                    date: "2024-01-15",
                    rates: {
                        USD: 1,
                        EUR: 0.85,
                        GBP: 0.73,
                        JPY: 110.25,
                        CAD: 1.25,
                        AUD: 1.35,
                        CHF: 0.92,
                        CNY: 6.45,
                        RUB: 75.50
                    }
                }
            }
        }]
    }, {
        predicates: [{
            equals: {
                method: 'GET',
                path: '/api/rates/usd'
            }
        }],
        responses: [{
            is: {
                statusCode: 200,
                headers: {
                    'Content-Type': 'application/json'
                },
                body: {
                    currency: "USD",
                    rates: {
                        EUR: 0.85,
                        GBP: 0.73,
                        JPY: 110.25,
                        RUB: 75.50
                    },
                    timestamp: "2024-01-15T10:30:00Z"
                }
            }
        }]
    }, {
        predicates: [{
            equals: {
                method: 'GET',
                path: '/api/rates/eur'
            }
        }],
        responses: [{
            is: {
                statusCode: 200,
                headers: {
                    'Content-Type': 'application/json'
                },
                body: {
                    currency: "EUR",
                    rates: {
                        USD: 1.1765,
                        GBP: 0.8588,
                        JPY: 129.70,
                        RUB: 88.82
                    },
                    timestamp: "2024-01-15T10:30:00Z"
                }
            }
        }]
    }, {
        predicates: [{
            equals: {
                method: 'GET',
                path: '/api/convert'
            },
            and: [{
                exists: {
                    query: {
                        from: true,
                        to: true,
                        amount: true
                    }
                }
            }]
        }],
        responses: [{
            is: {
                statusCode: 200,
                headers: {
                    'Content-Type': 'application/json'
                },
                body: {
                    success: true,
                    query: {
                        from: "{{request.query.from}}",
                        to: "{{request.query.to}}",
                        amount: "{{request.query.amount}}"
                    },
                    result: 85.0,
                    rate: 0.85
                }
            }
        }]
    }]
};

async function createImposter() {
    try {
        const response = await axios.post('http://localhost:2525/imposters', imposterConfig);
        console.log('Imposter created successfully on port 8080');
        console.log('Available endpoints:');
        console.log('GET /api/rates - все курсы валют');
        console.log('GET /api/rates/usd - курсы USD');
        console.log('GET /api/rates/eur - курсы EUR');
        console.log('GET /api/convert?from=USD&to=EUR&amount=100 - конвертация');
    } catch (error) {
        console.error('Error creating imposter:', error.message);
    }
}

createImposter();