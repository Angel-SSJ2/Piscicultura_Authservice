const express = require('express');
const cors = require('cors');
const morgan = require('morgan');
const { corsOptions } = require('./config/cors-configuration');
const { helmetConfig } = require('./config/helmet-configuration');

const app = express();

// Middlewares
app.use(helmetConfig);
app.use(cors(corsOptions));
app.use(express.json());
app.use(morgan('dev'));

// Rutas
app.use('/api/v1/auth', require('./routes/auth.routes'));

// Health check endpoint
app.get('/api/v1/health', (req, res) => {
    res.status(200).json({ ok: true, message: 'AuthService funcionando correctamente' });
});

module.exports = app;