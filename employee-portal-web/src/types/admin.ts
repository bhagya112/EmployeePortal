export interface Employee {
    id: string;
    name: string;
}

export interface Meeting {
    id?: number;
    title: string;
    scheduledTime: string;
    departmentId: number;
}

export interface Department {
    id: number;
    name: string;
    description: string;
    employees: Employee[];
    meetings: Meeting[];
}
//export default Department;