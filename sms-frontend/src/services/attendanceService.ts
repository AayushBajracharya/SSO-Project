import type { Attendance, CreateAttendanceDto } from "../types/attendance";
import apiClient from "./tokenManagement/apiClient";

export const getAttendanceByStudent = async (
  studentId: number,
): Promise<Attendance[]> =>
  (await apiClient.get<Attendance[]>(`/attendance/student/${studentId}`)).data;

export const getAttendanceByCourse = async (
  courseId: number,
  date: string,
): Promise<Attendance[]> =>
  (
    await apiClient.get<Attendance[]>(
      `/attendance/course/${courseId}?date=${date}`,
    )
  ).data;

export const markAttendance = async (dto: CreateAttendanceDto): Promise<void> =>
  void (await apiClient.post("/attendance", dto));

export const updateAttendance = async (
  id: number,
  status: string,
): Promise<void> =>
  void (await apiClient.patch(`/attendance/${id}`, JSON.stringify(status)));
