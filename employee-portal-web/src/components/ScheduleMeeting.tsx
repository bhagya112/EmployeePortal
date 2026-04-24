import * as React from 'react'; // FIX: default-import resolved
import { useState, useEffect } from 'react';
import api from '../api/axiosInstance';
import { useNavigate, Link } from 'react-router-dom';
import type { Department } from '../types/admin';

const ScheduleMeeting: React.FC = () => {
    const [departments, setDepartments] = useState<Department[]>([]);
    const [formData, setFormData] = useState({ title: '', scheduledTime: '', departmentId: '' });
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchDepts = async () => {
            try {
                const response = await api.get('/departments');
                setDepartments(response.data);
            } catch (err) {
                console.error("Error fetching departments", err);
            }
        };
        fetchDepts();
    }, []);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setLoading(true);
        try {
            await api.post('/meetings', {
                title: formData.title,
                scheduledTime: formData.scheduledTime,
                departmentId: parseInt(formData.departmentId)
            });
            alert("Meeting scheduled successfully!");
            navigate('/dashboard');
        } catch (error) {
            alert("Error scheduling meeting.");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="auth-container">
            <div className="auth-card">
                <h2>Schedule Meeting</h2>
                <form onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label>Meeting Title</label>
                        <input
                            type="text"
                            className="form-control"
                            placeholder="e.g. Monthly Sync"
                            value={formData.title}
                            onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                            required
                        />
                    </div>

                    <div className="form-group">
                        <label>Date & Time</label>
                        <input
                            type="datetime-local"
                            className="form-control"
                            value={formData.scheduledTime}
                            onChange={(e) => setFormData({ ...formData, scheduledTime: e.target.value })}
                            required
                        />
                    </div>

                    <div className="form-group">
                        <label>Target Department</label>
                        <select
                            className="form-control"
                            value={formData.departmentId}
                            onChange={(e) => setFormData({ ...formData, departmentId: e.target.value })}
                            required
                        >
                            <option value="">-- Select Department --</option>
                            {departments.map(dept => (
                                <option key={dept.id} value={dept.id}>{dept.name}</option>
                            ))}
                        </select>
                    </div>

                    <button type="submit" className="btn-primary" disabled={loading}>
                        {loading ? "Processing..." : "Confirm Schedule"}
                    </button>
                </form>
                <div className="auth-footer">
                    <Link to="/DepartmentReport">Back to Report</Link>
                </div>
            </div>
        </div>
    );
};

export default ScheduleMeeting;