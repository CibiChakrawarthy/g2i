using System;
using MoviesRepository.Data.Models;
using System.Collections.Generic;
using System.Data.SQLite;

namespace MoviesRepository.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private SQLiteConnection connection;

        public CategoryRepository(SQLiteConnection connection)
        {
            this.connection = connection;
        }

        public long Count()
        {
            throw new NotImplementedException();
        }

        public Category Find(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Category> FindAll()
        {
            throw new NotImplementedException();
        }

        public Category FindByName(string name)
        {
            throw new NotImplementedException();
        }

        public bool Save(Category category)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Helper method for instantiating object from single database row.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <returns>The category</returns>
        private static Category Convert(SQLiteDataReader reader)
        {
            var id = reader.GetInt32(0);
            string name = reader.GetString(1);
            Category category = new Category(name, id);
            return category;
        }
    }
}