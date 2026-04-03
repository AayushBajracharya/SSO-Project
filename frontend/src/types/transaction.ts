export interface Transaction {
  transactionId: number;
  studentId: number;
  user: string;
  userId: number;
  bookId: number;
  transactionType: "Borrow" | "Return";
  date: string;
  studentName?: string;
  bookTitle?: string;
  username?: string;
}
