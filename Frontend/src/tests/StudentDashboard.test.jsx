
import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import StudentDashboard from '../pages/StudentDashboard';
import studentService from '../services/studentService';
import { useAuth } from '../context/AuthContext';

jest.mock('../services/studentService', () => ({
  __esModule: true,
  default: {
    getAll: jest.fn(),
    getById: jest.fn()
  }
}));

jest.mock('../context/AuthContext', () => ({
  useAuth: jest.fn()
}));

describe('StudentDashboard - Role-based UI', () => {
  beforeEach(() => {
    jest.clearAllMocks();

    useAuth.mockReturnValue({
      user: {
        name: 'Test Student',
        email: 'student@test.com',
        role: 'Student'
      },
      logout: jest.fn()
    });

    studentService.getAll.mockResolvedValue([]);
  });

  test('displays student dashboard for Student role', async () => {
    render(
      <MemoryRouter>
        <StudentDashboard />
      </MemoryRouter>
    );

    expect(
      await screen.findByText('Student Dashboard')
    ).toBeInTheDocument();

    expect(screen.getByRole('heading', { name: /welcome,\s*test student/i }))
  .toBeInTheDocument();
  });

  test('does not display teacher-only management controls', async () => {
    render(
      <MemoryRouter>
        <StudentDashboard />
      </MemoryRouter>
    );

    await screen.findByText('Student Dashboard');

    expect(
      screen.queryByRole('button', { name: /add student/i })
    ).not.toBeInTheDocument();

    expect(
      screen.queryByRole('button', { name: /edit/i })
    ).not.toBeInTheDocument();

    expect(
      screen.queryByRole('button', { name: /delete/i })
    ).not.toBeInTheDocument();
  });
});
