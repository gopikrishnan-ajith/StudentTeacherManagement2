import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import studentService from '../services/studentService';

const StudentDashboard = () => {
    const { user, logout } = useAuth();
    const navigate = useNavigate();

    const [students, setStudents] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        const fetchStudents = async () => {
            try {
                const data = await studentService.getAll();
                setStudents(data);
            } catch (err) {
                setError(
                    err.response?.status === 401
                        ? 'Your session has expired. Please log in again.'
                        : 'Unable to load student records.'
                );
            } finally {
                setLoading(false);
            }
        };

        fetchStudents();
    }, []);

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    return (
        <div className="dashboard-container">
            <header>
                <h1>Student Dashboard</h1>
                <button onClick={handleLogout}>Logout</button>
            </header>

            <section>
                <h2>Welcome, {user?.name}</h2>
                <p>Email: {user?.email}</p>
                <p>Role: Student</p>
            </section>

            <section>
                <h2>Student Records</h2>

                {loading && <p>Loading student records...</p>}

                {error && <p className="error-message">{error}</p>}

                {!loading && !error && (
                    students.length === 0 ? (
                        <p>No student records found.</p>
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
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    )
                )}
            </section>
        </div>
    );
};

export default StudentDashboard;