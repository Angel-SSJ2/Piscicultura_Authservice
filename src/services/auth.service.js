const User = require('../models/User');
const bcrypt = require('bcryptjs');
const jwt = require('jsonwebtoken');

const generateJWT = (uid, rol) => {
    return new Promise((resolve, reject) => {
        const payload = { uid, rol };
        jwt.sign(
            payload,
            process.env.JWT_SECRET,
            {
                expiresIn: '24h',
            },
            (err, token) => {
                if (err) {
                    console.log(err);
                    reject('No se pudo generar el token');
                }
                resolve(token);
            }
        );
    });
};

const registerUser = async (data) => {
    const { correo, contrasena, nombre, apellido, telefono } = data;

    // Verificar si el correo ya existe
    const existeCorreo = await User.findOne({ correo });
    if (existeCorreo) {
        throw new Error('El correo ya está registrado');
    }

    // Hash de contraseña
    const salt = bcrypt.genSaltSync(10);
    const passwordHashed = bcrypt.hashSync(contrasena, salt);

    // Crear usuario
    const user = new User({
        nombre,
        apellido,
        correo,
        telefono,
        contrasena: passwordHashed,
        rol: 'User'
    });

    await user.save();

    // Generar JWT
    const token = await generateJWT(user._id, user.rol);

    return { user, token };
};

const loginUser = async (correo, contrasena) => {
    // Buscar usuario por correo
    const user = await User.findOne({ correo });
    if (!user) {
        throw new Error('Credenciales incorrectas');
    }

    // Verificar contraseña
    const validPassword = bcrypt.compareSync(contrasena, user.contrasena);
    if (!validPassword) {
        throw new Error('Credenciales incorrectas');
    }

    // Generar JWT
    const token = await generateJWT(user._id, user.rol);

    return { user, token };
};

const getUserProfile = async (userId) => {
    const user = await User.findById(userId);
    if (!user) {
        throw new Error('Usuario no encontrado');
    }
    return user;
};

module.exports = {
    registerUser,
    loginUser,
    getUserProfile,
    generateJWT
};