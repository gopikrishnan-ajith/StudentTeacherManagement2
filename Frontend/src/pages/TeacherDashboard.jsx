
import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import teacherService from '../services/teacherService';

const emptyForm = {
    name: '',
    email: '',
    age: '',
    department: ''
};

const TeacherDashboard = () => {
    const { user, logout } = useAuth();
    const navigate = useNavigate();

    const [students, setStudents] = useState([]);
    const [formData, setFormData] = useState(emptyForm);
    const [editingId, setEditingId] = useState(null);
    const [showForm, setShowForm] = useState(false);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState('');
    const [message, setMessage] = useState('');

    const fetchStudents = async () => {
        try {
            setError('');
            const data = await teacherService.getAll();
            setStudents(data);
        } catch (err) {
            setError('Unable to load student records.');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchStudents();
    }, []);

    const handleChange = (e) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value
        });
    };

    const openAddForm = () => {
        setEditingId(null);
        setFormData(emptyForm);
        setError('');
        setMessage('');
        setShowForm(true);
    };

    const openEditForm = (student) => {
        setEditingId(student.studentId);
        setFormData({
            name: student.name,
            email: student.email,
            age: String(student.age),
            department: student.department
        });
        setError('');
        setMessage('');
        setShowForm(true);
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setSaving(true);
        setError('');
        setMessage('');

        const studentData = {
            name: formData.name.trim(),
            email: formData.email.trim(),
            age: Number(formData.age),
            department: formData.department.trim()
        };

        try {
            if (editingId !== null) {
                await teacherService.update(editingId, studentData);
                setMessage('Student updated successfully.');
            } else {
                await teacherService.create(studentData);
                setMessage('Student added successfully.');
            }

            setShowForm(false);
            setFormData(emptyForm);
            setEditingId(null);

            await fetchStudents();
        } catch (err) {
            setError(
                err.response?.data?.message ||
                'Unable to save student details.'
            );
        } finally {
            setSaving(false);
        }
    };

    const handleDelete = async (id) => {
        const confirmed = window.confirm(
            'Are you sure you want to delete this student?'
        );

        if (!confirmed) return;

        setError('');
        setMessage('');

        try {
            await teacherService.delete(id);
            setMessage('Student deleted successfully.');
            await fetchStudents();
        } catch (err) {
            setError(
                err.response?.data?.message ||
                'Unable to delete student.'
            );
        }
    };

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    return (
        <div className="dashboard-container">
            <header className="dashboard-header">
                <div>
                    <h1>Teacher Dashboard</h1>
                    <p>Welcome, {user?.name}</p>
                    <p>{user?.email}</p>
                </div>

                <button onClick={handleLogout}>Logout</button>
            </header>

            <main>
                <div className="section-header">
                    <h2>Student Management</h2>
                    <button onClick={openAddForm}>
                        + Add Student
                    </button>
                </div>

                {message && (
                    <p className="success-message">{message}</p>
                )}

                {error && (
                    <p className="error-message">{error}</p>
                )}

                {showForm && (
                    <section className="student-form">
                        <h3>
                            {editingId !== null
                                ? 'Edit Student'
                                : 'Add New Student'}
                        </h3>

                        <form onSubmit={handleSubmit}>
                            <label>Student Name</label>
                            <input
                                type="text"
                                name="name"
                                value={formData.name}
                                onChange={handleChange}
                                required
                                maxLength={100}
                            />

                            <label>Email</label>
                            <input
                                type="email"
                                name="email"
                                value={formData.email}
                                onChange={handleChange}
                                required
                            />

                            <label>Age</label>
                            <input
                                type="number"
                                name="age"
                                value={formData.age}
                                onChange={handleChange}
                                min="1"
                                max="120"
                                required
                            />

                            <label>Department</label>
                            <input
                                type="text"
                                name="department"
                                value={formData.department}
                                onChange={handleChange}
                                required
                            />

                            <button type="submit" disabled={saving}>
                                {saving
                                    ? 'Saving...'
                                    : editingId !== null
                                        ? 'Update Student'
                                        : 'Add Student'}
                            </button>

                            <button
                                type="button"
                                onClick={() => setShowForm(false)}
                                disabled={saving}
                            >
                                Cancel
                            </button>
                        </form>
                    </section>
                )}

                <section className="student-table-section">
                    {loading ? (
                        <p>Loading student records...</p>
                    ) : students.length === 0 ? (
                        <p>No student records found. Add your first student!</p>
                    ) : (
                        <div className="table-container">
                            <table>
                                <thead>
                                    <tr>
                                        <th>ID</th>
                                        <th>Name</th>
                                        <th>Email</th>
                                        <th>Age</th>
                                        <th>Department</th>
                                        <th>Actions</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {students.map((student) => (
                                        <tr key={student.studentId}>
                                            <td>{student.studentId}</td>
                                            <td>{student.name}</td>
                                            <td>{student.email}</td>
                                            <td>{student.age}</td>
                                            <td>{student.department}</td>
                                            <td>
                                                <button
                                                    onClick={() =>
                                                        openEditForm(student)
                                                    }
                                                >
                                                    Edit
                                                </button>

                                                <button
                                                    onClick={() =>
                                                        handleDelete(
                                                            student.studentId
                                                        )
                                                    }
                                                >
                                                    Delete
                                                </button>
                                            </td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    )}
                </section>
            </main>
        </div>
    );
};

export default TeacherDashboard;
