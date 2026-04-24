import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import api from '../api/axiosInstance';

const Navbar: React.FC = () => {
    const navigate = useNavigate();
    const userName = localStorage.getItem('userName'); // Check if user is logged in
  
    const handleLogout = async () => {
        try {
          await api.post('/account/logout');
        } catch (error) {
            console.warn("Server-side logout failed, but clearing local session anyway.");
        } finally {
            // ALWAYS do this, regardless of server success or failure
            localStorage.removeItem('userName');
            localStorage.removeItem('userId');
            localStorage.removeItem('token'); // Don't forget the token!

            navigate('/login');
            window.location.reload();
        }
    };
    return (
        <nav className="navbar navbar-expand-lg navbar-dark shadow-sm" style={{ backgroundColor: '#0f2027', marginBottom: '20px' }}>
            <div className="container">
                <Link className="navbar-brand fw-bold" to="/DepartmentReport">Employee Portal</Link>

                <div className="collapse navbar-collapse">
                    <ul className="navbar-nav me-auto">
                        {userName && (
                            <>
                                <li className="nav-item">
                                    <Link className="nav-link" to="/DepartmentReport">Report</Link>
                                </li>
                                <li className="nav-item">
                                    <Link className="nav-link" to="/add-department">Add Dept</Link>
                                </li>
                                <li className="nav-item">
                                    <Link className="nav-link" to="/allocate">Allocate Staff</Link>
                                </li>
                                <li className="nav-item">
                                    <Link className="nav-link" to="/schedule-meeting">Meetings</Link>
                                </li>
                            </>
                        )}
                    </ul>

                    <ul className="navbar-nav ms-auto">
                        {userName ? (
                            <>
                                <li className="nav-item">
                                    <span className="nav-link text-info fw-bold">Hello, {userName}!</span>
                                </li>
                                <li className="nav-item">
                                    <button onClick={handleLogout} className="btn btn-outline-danger btn-sm ms-2 mt-1">Logout</button>
                                </li>
                            </>
                        ) : (
                            <>
                                <li className="nav-item">
                                    <Link className="nav-link" to="/login">Login</Link>
                                </li>
                                <li className="nav-item">
                                    <Link className="nav-link" to="/register">Register</Link>
                                </li>
                            </>
                        )}
                    </ul>
                </div>
            </div>
        </nav>
    );
};

export default Navbar;