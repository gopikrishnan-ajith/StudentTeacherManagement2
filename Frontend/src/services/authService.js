import api, { setAccessToken, clearAccessToken } from './api';

const authService = {
    async register(userData) {
        const response = await api.post('/auth/register', userData);
        return response.data;
    },

    async login(credentials) {
        const response = await api.post('/auth/login', credentials);

        const { token, name, email, role, expiresAtUtc } = response.data;

        // Store JWT in memory, not in the UI or browser storage.
        setAccessToken(token);

        return {
            name,
            email,
            role,
            expiresAtUtc
        };
    },

    logout() {
        clearAccessToken();
    }
};

export default authService;