const { Router } = require('express');
const { register, login, getProfile, validateToken } = require('../controllers/auth.controller');
const { validateJWT } = require('../middlewares/validateJWT');
const { validateFields } = require('../middlewares/validateFields');
const { registerValidation, loginValidation } = require('../middlewares/authValidations');

const router = Router();

// Rutas públicas
router.post('/register', [
    ...registerValidation,
    validateFields
], register);

router.post('/login', [
    ...loginValidation,
    validateFields
], login);

// Rutas privadas
router.get('/profile', validateJWT, getProfile);

// Ruta para validar el token desde otros microservicios
router.get('/validate-token', validateJWT, validateToken);

module.exports = router;