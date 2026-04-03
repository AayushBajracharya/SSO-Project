import { useState, useEffect, FormEvent } from "react";
import { Book } from "../../types/books";
import { Author } from "../../types/authors";
import { getAuthors } from "../../services/AuthorService";

interface BookFormProps {
  book?: Book | null;
  isEdit: boolean;
  onSubmit: (book: Book) => void;
}

const BookForm: React.FC<BookFormProps> = ({ book, isEdit, onSubmit }) => {
  const [formData, setFormData] = useState<Book>({
    bookId: 0,
    title: "",
    authorId: 0,
    genre: "",
    isbn: "",
    quantity: 0,
    author: { authorID: 0, name: "", bio: "" },
  });

  const [authors, setAuthors] = useState<Author[]>([]);
  const [authorsLoading, setAuthorsLoading] = useState(false);

  // Fetch authors for dropdown on mount
  useEffect(() => {
    const fetchAuthors = async () => {
      setAuthorsLoading(true);
      try {
        const data = await getAuthors();
        setAuthors(data);
      } catch (err) {
        console.error("Failed to load authors:", err);
      } finally {
        setAuthorsLoading(false);
      }
    };
    fetchAuthors();
  }, []);

  // Populate form when editing
  useEffect(() => {
    if (book) setFormData(book);
  }, [book]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value, type } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: type === "number" ? Number(value) : value,
    }));
  };

  // When an author is selected from dropdown, fill all 3 author fields
  const handleAuthorSelect = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const selectedId = Number(e.target.value);
    const selected = authors.find((a) => a.authorID === selectedId);
    if (!selected) return;

    setFormData((prev) => ({
      ...prev,
      authorId: selected.authorID,
      author: {
        authorID: selected.authorID,
        name: selected.name,
        bio: selected.bio,
      },
    }));
  };

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    onSubmit({ ...formData, authorId: formData.author.authorID });
  };

  return (
    <div className="bg-[#E3E3E3] p-6 rounded-lg shadow-md mb-4">
      <form onSubmit={handleSubmit}>
        <input type="hidden" name="bookId" value={formData.bookId} />

        {/* Title */}
        <div className="mb-3">
          <label className="text-sm font-medium">Title</label>
          <input
            type="text"
            name="title"
            value={formData.title}
            onChange={handleChange}
            required
            className="w-full p-2 bg-gray-200 rounded-md"
          />
        </div>

        <div className="grid grid-cols-2 gap-4 mb-3">
          {/* Genre */}
          <div>
            <label className="text-sm font-medium">Genre</label>
            <input
              type="text"
              name="genre"
              value={formData.genre}
              onChange={handleChange}
              required
              className="w-full p-2 bg-gray-200 rounded-md"
            />
          </div>

          {/* ISBN */}
          <div>
            <label className="text-sm font-medium">ISBN</label>
            <input
              type="text"
              name="isbn"
              value={formData.isbn}
              onChange={handleChange}
              required
              className="w-full p-2 bg-gray-200 rounded-md"
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4 mb-3">
          {/* Quantity */}
          <div>
            <label className="text-sm font-medium">Quantity</label>
            <input
              type="number"
              name="quantity"
              value={formData.quantity}
              onChange={handleChange}
              required
              className="w-full p-2 bg-gray-200 rounded-md"
            />
          </div>

          {/* Author Dropdown */}
          <div className="mb-3">
            <label className="text-sm font-medium">Select Author</label>
            <select
              value={formData.author.authorID || ""}
              onChange={handleAuthorSelect}
              required
              className="w-full p-2 bg-gray-200 rounded-md"
            >
              <option value="" disabled>
                {authorsLoading
                  ? "Loading authors..."
                  : "-- Select an author --"}
              </option>
              {authors.map((a) => (
                <option key={a.authorID} value={a.authorID}>
                  {a.name}
                </option>
              ))}
            </select>
          </div>
        </div>
        <button
          type="submit"
          className="bg-[#255D81] text-white px-5 py-2 rounded-md"
        >
          {isEdit ? "Update Book" : "Add Book"}
        </button>
      </form>
    </div>
  );
};

export default BookForm;
