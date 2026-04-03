import type { Grade, CreateGradeDto } from "../types/grade";
import apiClient from "./tokenManagement/apiClient";

export const getGradesByStudent = async (studentId: number): Promise<Grade[]> =>
  (await apiClient.get<Grade[]>(`/grade/student/${studentId}`)).data;

export const getGradesByCourse = async (courseId: number): Promise<Grade[]> =>
  (await apiClient.get<Grade[]>(`/grade/course/${courseId}`)).data;

export const addGrade = async (dto: CreateGradeDto): Promise<void> =>
  void (await apiClient.post("/grade", dto));

export const updateGrade = async (id: number, mark: number): Promise<void> =>
  void (await apiClient.put(`/grade/${id}`, { mark }));
