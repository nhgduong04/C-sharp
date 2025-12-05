namespace BookExam_NguyenHoangDuong_22103100098_DHTI16A2HN.Models
{
    public class Data
    {
        public static List<Author> Authors = new List<Author>
        {
            new Author{ Id = 1, Name = "Nguyễn Nhật Ánh", Email = "nna@gmail.com", BirthYear = 1955 },
            new Author { Id = 2, Name = "Nguyễn Du", Email = "nguyendu@gmail.com", BirthYear = 1766 },
            new Author { Id = 3, Name = "Nam Cao", Email = "namcao@gmail.com", BirthYear = 1915 },
            new Author { Id = 4, Name = "Hồ Chí Minh", Email = "hcm@gmail.com", BirthYear = 1890 }
        };

        public static List<Book> Books = new List<Book>
        {
            new Book
            {
                Id = 1,
                Title = "Tôi thấy hoa vàng trên cỏ xanh",
                Price = 95000,
                PublishYear = 2010,
                CoverImage = "01.jpg",
                Description = "Cuốn sách về tuổi thơ dữ dội",
                AuthorId = 1
            },
            new Book
            {
                Id = 2,
                Title = "Truyện Kiều",
                Price = 150000,
                PublishYear = 1820,
                CoverImage = "02.jpg",
                Description = "Tác phẩm kinh điển văn học Việt Nam",
                AuthorId = 2
            },
            new Book
            {
                Id = 3,
                Title = "Chí Phèo",
                Price = 45000,
                PublishYear = 1941,
                CoverImage = "03.jpg",
                Description = "Truyện ngắn nổi tiếng của Nam Cao",
                AuthorId = 3
            },
            new Book
            {
                Id = 4,
                Title = "Nhật kí trong tù",
                Price = 999999,
                PublishYear = 1942,
                CoverImage = "04.jpg",
                Description = "Tập thơ của Hồ Chủ tịch sáng tác trong tù",
                AuthorId = 4
            }
        };
    }
}
