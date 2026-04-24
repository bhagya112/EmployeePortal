import React, { useEffect, useState } from 'react';
import axios from 'axios';
import api from '../api/axiosInstance'; 
import type { Department } from '../types/admin';
import { useNavigate } from 'react-router-dom';

const DepartmentReport: React.FC = () => {
    const [report, setReport] = useState<Department[]>([]);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchReport = async () => {
            try {
                
                const res = await api.get('/departments/report');
                setReport(res.data);
            } catch (err: any) {
                if (axios.isAxiosError(err)) {
                    
                    if (err.response?.status === 401) {
                        console.warn("Session expired or unauthorized. Redirecting to login...");

                        localStorage.removeItem('userName');

                        navigate('/login');
                        return;
                    }

                    const message = err.response?.data?.message || 'Error fetching report';
                    console.error(message);
                }
            }
        };

        fetchReport();
    }, [navigate]);

    return (
        <div className="container mt-5" style={{ color: 'white' }}>
            <div className="d-flex justify-content-between mb-4">
                <h2>Department Report</h2>
                {/*<div>*/}
                {/*    <Link to="/add-department" className="btn btn-primary me-2">+ Add Dept</Link>*/}
                {/*    <Link to="/allocate" className="btn btn-success me-2">Allocate</Link>*/}
                {/*    <Link to="/schedule-meeting" className="btn btn-warning">Schedule Meeting</Link>*/}
                {/*</div>*/}
            </div>

            <table className="table table-light table-hover rounded shadow">
                <thead className="table-dark">
                    <tr>
                        <th>Department</th>
                        <th>Employees</th>
                        <th>Upcoming Meetings</th>
                    </tr>
                </thead>
                <tbody>
                    {report.map(dept => (
                        <tr key={dept.id}>
                            <td>
                                <strong>{dept.name}</strong><br />
                                <small className="text-muted">{dept.description}</small>
                            </td>
                            <td>
                                <ul className="mb-0">
                                    {dept.employees?.map(e => <li key={e.id}>{e.name}</li>)}
                                </ul>
                            </td>
                            <td>
                                <ul className="mb-0">
                                    {dept.meetings?.map(m => (
                                        <li key={m.id}>
                                            {m.title} ({new Date(m.scheduledTime).toLocaleString()})
                                        </li>
                                    ))}
                                </ul>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default DepartmentReport;