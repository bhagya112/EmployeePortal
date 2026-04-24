import React, { useEffect, useState } from 'react';
import api from '../api/axiosInstance';
import { useNavigate } from 'react-router-dom';
import type { Employee, Department } from '../types/admin';

const Allocate: React.FC = () => {
    const [employees, setEmployees] = useState<Employee[]>([]);
    const [departments, setDepartments] = useState<Department[]>([]);
    const [selection, setSelection] = useState({ employeeId: '', departmentId: '' });
    const navigate = useNavigate();

    useEffect(() => {
        api.get('/employees').then(res => setEmployees(res.data));
        api.get('/departments').then(res => setDepartments(res.data));
    }, []);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        try {
            await api.post('/employees/allocate', selection);
            alert("Allocation Successful!");
            navigate('/DepartmentReport');
        } catch (err) { alert("Error allocating employee"); }
    };

    return (
        <div className="auth-container">
            <div className="auth-card">
                <h2>Allocate Employee</h2>
                <form onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label>Select Employee</label>
                        <select className="form-control" onChange={e => setSelection({ ...selection, employeeId: e.target.value })} required>
                            <option value="">-- Choose --</option>
                            {employees.map(e => <option key={e.id} value={e.id}>{e.name}</option>)}
                        </select>
                    </div>
                    <div className="form-group">
                        <label>Select Department</label>
                        <select className="form-control" onChange={e => setSelection({ ...selection, departmentId: e.target.value })} required>
                            <option value="">-- Choose --</option>
                            {departments.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
                        </select>
                    </div>
                    <button type="submit" className="btn-primary">Allocate to Department</button>
                </form>
            </div>
        </div>
    );
};

export default Allocate;