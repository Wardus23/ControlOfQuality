const mb = require('mountebank');
const settings = {
    port: 2525,
    allowInjection: true
};

mb.create(settings)
    .then(() => {
        console.log('Mountebank server running on port 2525');
    })
    .catch(error => {
        console.error('Error starting Mountebank:', error);
    });