require('dotenv').config();
const app = require('./src/app');
const { connectWithRetry } = require('./src/config/db');
const { createInitialAdmin } = require('./src/config/initial-setup');

const PORT = process.env.PORT || 3002;

const startServer = async () => {
    try {
        await connectWithRetry();
        await createInitialAdmin();

        app.listen(PORT, () => {
            console.log(`AuthService ejecutándose en el puerto ${PORT}`);
        });
    } catch (error) {
        console.error('Error al iniciar el servidor:', error);
        process.exit(1);
    }
};

startServer();