
import { render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import TeacherDashboard from '../pages/TeacherDashboard';
import teacherService from '../services/teacherService';
import { useAuth } from '../context/AuthContext';

jest.mock('../services/teacherService', () => ({
  __esModule: true,
  default: {
    getAll: jest.fn(),
    getById: jest.fn(),
    create: jest.fn(),
    update: jest.fn(),
    delete: jest.fn()
  }
}));

jest.mock('../context/AuthContext', () => ({
  useAuth: jest.fn()
}));

describe('TeacherDashboard', () => {
  beforeEach(() => {
    jest.clearAllMocks();

    useAuth.mockReturnValue({
      user: {
        name: 'Test Teacher',
        email: 'teacher@test.com',
        role: 'Teacher'
      },
      logout: jest.fn()
    });
  });

  test('displays student records when API call succeeds', async () => {
    teacherService.getAll.mockResolvedValue([
      {
        id: 1,
        name: 'Arun',
        email: 'arun@test.com',
        age: 20,
        department: 'IT'
      }
    ]);

    render(
      <MemoryRouter>
        <TeacherDashboard />
      </MemoryRouter>
    );

    expect(await screen.findByText('Arun')).toBeInTheDocument();
    expect(screen.getByText('arun@test.com')).toBeInTheDocument();
  });

  test('displays an error when API call fails', async () => {
    teacherService.getAll.mockRejectedValue(
      new Error('Unable to load students')
    );

    render(
      <MemoryRouter>
        <TeacherDashboard />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(
        screen.getByText(/unable to load student records/i)
      ).toBeInTheDocument();
    });
  });
});
