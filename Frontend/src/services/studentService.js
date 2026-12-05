import api from './api';

const studentService = {
    async getAll() {
        const response = await api.get('/student');
        return response.data;
    },

    async getById(id) {
        const response = await api.get(`/student/${id}`);
        return response.data;
    }
};

export default studentService;