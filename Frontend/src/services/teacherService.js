import api from './api';

const teacherService = {
    // Retrieve all student records
    async getAll() {
        const response = await api.get('/student');
        return response.data;
    },

    // Add a new student
    async create(studentData) {
        const response = await api.post('/student', studentData);
        return response.data;
    },

    // Update an existing student
    async update(id, studentData) {
        const response = await api.put(`/student/${id}`, studentData);
        return response.data;
    },

    // Delete a student
    async delete(id) {
        const response = await api.delete(`/student/${id}`);
        return response.data;
    }
};

export default teacherService;