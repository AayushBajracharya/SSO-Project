import type { Enrollment, CreateEnrollmentDto } from "../types/enrollment";
import apiClient from "./tokenManagement/apiClient";

export const getEnrollmentsByStudent = async (
  studentId: number,
): Promise<Enrollment[]> =>
  (await apiClient.get<Enrollment[]>(`/enrollment/student/${studentId}`)).data;

export const getEnrollmentsByCourse = async (
  courseId: number,
): Promise<Enrollment[]> =>
  (await apiClient.get<Enrollment[]>(`/enrollment/course/${courseId}`)).data;

export const enroll = async (dto: CreateEnrollmentDto): Promise<void> =>
  void (await apiClient.post("/enrollment", dto));

export const unenroll = async (id: number): Promise<void> =>
  void (await apiClient.delete(`/enrollment/${id}`));
