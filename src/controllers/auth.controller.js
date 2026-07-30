const authService = require('../services/auth.service');

const register = async (req, res) => {
    try {
        const result = await authService.registerUser(req.body);
        res.status(201).json({
            ok: true,
            msg: 'Registro exitoso',
            user: result.user,
            token: result.token
        });
    } catch (error) {
        if (error.message === 'El correo ya está registrado') {
            return res.status(409).json({ ok: false, msg: error.message });
        }
        console.error(error);
        res.status(500).json({ ok: false, msg: 'Error interno del servidor' });
    }
};

const login = async (req, res) => {
    const { correo, contrasena } = req.body;
    try {
        const result = await authService.loginUser(correo, contrasena);
        res.status(200).json({
            ok: true,
            msg: 'Login exitoso',
            user: result.user,
            token: result.token
        });
    } catch (error) {
        if (error.message === 'Credenciales incorrectas') {
            return res.status(401).json({ ok: false, msg: error.message });
        }
        console.error(error);
        res.status(500).json({ ok: false, msg: 'Error interno del servidor' });
    }
};

const getProfile = async (req, res) => {
    try {
        // req.user viene del middleware validateJWT
        const user = await authService.getUserProfile(req.user._id);
        res.status(200).json({
            ok: true,
            msg: 'Perfil obtenido exitosamente',
            user
        });
    } catch (error) {
        console.error(error);
        res.status(500).json({ ok: false, msg: 'Error interno del servidor' });
    }
};

const validateToken = async (req, res) => {
    // Si llega aquí, el middleware validateJWT ya validó el token y asignó req.user
    res.status(200).json({
        ok: true,
        user: req.user
    });
};

module.exports = {
    register,
    login,
    getProfile,
    validateToken
};