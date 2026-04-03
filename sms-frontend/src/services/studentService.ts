import type { Student, CreateStudentDto } from "../types/student";
import apiClient from "./tokenManagement/apiClient";

export const getStudents = async (): Promise<Student[]> => {
  const res = await apiClient.get<Student[]>("/student");
  return res.data;
};

export const getStudentById = async (id: number): Promise<Student> => {
  const res = await apiClient.get<Student>(`/student/${id}`);
  return res.data;
};

export const addStudent = async (dto: CreateStudentDto): Promise<void> => {
  await apiClient.post("/student", dto);
};

export const updateStudent = async (
  id: number,
  dto: CreateStudentDto,
): Promise<void> => {
  await apiClient.put(`/student/${id}`, dto);
};

export const deleteStudent = async (id: number): Promise<void> => {
  await apiClient.delete(`/student/${id}`);
};
