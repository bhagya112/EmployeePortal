import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import Navbar from './components/Navbar';
import Login from './components/Login';
import Register from './components/Register';
// 1. MAKE SURE THIS IMPORT IS HERE
import DepartmentReport from './components/DepartmentReport';
import AddDepartment from './components/AddDepartment';
import Allocate from './components/Allocate';
import ScheduleMeeting from './components/ScheduleMeeting';
import './App.css';
import React from 'react';

function App() {
    return (
        <Router>
            <Navbar />
            <div className="container">
                <Routes>
                    <Route path="/login" element={<Login />} />
                    <Route path="/register" element={<Register />} />

                    {/* 2. CHANGE THIS LINE from <h1>Welcome...</h1> to <DepartmentReport /> */}
                    <Route path="/DepartmentReport" element={<DepartmentReport />} />

                    <Route path="/add-department" element={<AddDepartment />} />
                    <Route path="/allocate" element={<Allocate />} />
                    <Route path="/schedule-meeting" element={<ScheduleMeeting />} />

                    <Route path="/" element={<Navigate to="/login" />} />
                </Routes>
            </div>
        </Router>
    );
}

export default App;