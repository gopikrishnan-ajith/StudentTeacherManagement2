import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const Register = () => {
    const { register } = useAuth();
    const navigate = useNavigate();

    const [formData, setFormData] = useState({
        name: '',
        dob: '',
        designation: 'Student',
        email: '',
        password: '',
        teacherRegistrationCode: ''
    });

    const [error, setError] = useState('');
    const [success, setSuccess] = useState('');
    const [loading, setLoading] = useState(false);

    const handleChange = (e) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value
        });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');
        setSuccess('');
        setLoading(true);

        try {
            const registrationData = { ...formData };

            if (registrationData.designation === 'Student') {
                delete registrationData.teacherRegistrationCode;
            }

            await register(registrationData);

            setSuccess('Registration successful! Redirecting to login...');

            setTimeout(() => navigate('/login'), 1500);
        } catch (err) {
            setError(
                err.response?.data?.message ||
                'Registration failed. Please try again.'
            );
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="auth-container">
            <div className="auth-card">
                <h1>Create Account</h1>
                <p>Student & Teacher Management System</p>

                {error && <p className="error-message">{error}</p>}
                {success && <p className="success-message">{success}</p>}

                <form onSubmit={handleSubmit}>
                    <label>Full Name</label>
                    <input
                        type="text"
                        name="name"
                        value={formData.name}
                        onChange={handleChange}
                        required
                    />

                    <label>Date of Birth</label>
                    <input
                        type="date"
                        name="dob"
                        value={formData.dob}
                        onChange={handleChange}
                        required
                    />

                    <label>Account Type</label>
                    <select
                        name="designation"
                        value={formData.designation}
                        onChange={handleChange}
                    >
                        <option value="Student">Student</option>
                        <option value="Teacher">Teacher</option>
                    </select>

                    {formData.designation === 'Teacher' && (
                        <>
                            <label>Teacher Registration Code</label>
                            <input
                                type="password"
                                name="teacherRegistrationCode"
                                value={formData.teacherRegistrationCode}
                                onChange={handleChange}
                                required
                            />
                        </>
                    )}

                    <label>Email</label>
                    <input
                        type="email"
                        name="email"
                        value={formData.email}
                        onChange={handleChange}
                        required
                    />

                    <label>Password</label>
                    <input
                        type="password"
                        name="password"
                        value={formData.password}
                        onChange={handleChange}
                        minLength={8}
                        required
                    />

                    <button type="submit" disabled={loading}>
                        {loading ? 'Registering...' : 'Register'}
                    </button>
                </form>

                <p>
                    Already have an account? <Link to="/login">Login</Link>
                </p>
            </div>
        </div>
    );
};

export default Register;