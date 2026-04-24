import React, { useState } from 'react';
import api from '../api/axiosInstance';
import { useNavigate, Link } from 'react-router-dom';

const AddDepartment: React.FC = () => {
    const [formData, setFormData] = useState({ name: '', description: '' });
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setLoading(true);
        try {
            await api.post('/departments', formData);
            alert("Department added successfully!");
            navigate('/DepartmentReport');
        } catch (error) {
            alert("Failed to add department. Please try again.");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="auth-container">
            <div className="auth-card">
                <h2>Add New Department</h2>
                <form onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label>Department Name</label>
                        <input
                            type="text"
                            className="form-control"
                            placeholder="e.g. IT, HR, Finance"
                            value={formData.name}
                            onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                            required
                        />
                    </div>
                    <div className="form-group">
                        <label>Description</label>
                        <textarea
                            className="form-control"
                            rows={3}
                            placeholder="Brief details about the department..."
                            value={formData.description}
                            onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                        />
                    </div>
                    <button type="submit" className="btn-primary" disabled={loading}>
                        {loading ? "Saving..." : "Save Department"}
                    </button>
                </form>
                <div className="auth-footer">
                    <Link to="/DepartmentReport">Back to Report</Link>
                </div>
            </div>
        </div>
    );
};

export default AddDepartment;