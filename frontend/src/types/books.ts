import { Author } from "./authors";

export interface Book {
  bookId: number;
  title: string;
  authorId: number;
  genre: string;
  isbn: string;
  quantity: number;
  author: Author;
}
