const mongoose = require('mongoose');

const connectWithRetry = async (retries = 5, delay = 5000) => {
    for (let i = 0; i < retries; i++) {
        try {
            await mongoose.connect(process.env.MONGODB_URI);
            console.log('Base de datos conectada exitosamente (AuthService)');
            return true;
        } catch (error) {
            console.error(`Intento de conexión a BD fallido (${i + 1}/${retries}). Reintentando en ${delay / 1000}s...`);
            if (i === retries - 1) {
                console.error('Error crítico: No se pudo conectar a la base de datos después de varios intentos.');
                process.exit(1);
            }
            await new Promise((res) => setTimeout(res, delay));
        }
    }
};

module.exports = { connectWithRetry };