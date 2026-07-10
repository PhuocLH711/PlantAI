using PlantcareAI.DTOs;
using PlantcareAI.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PlantcareAI.Services
{
    public class CategoryService : IDisposable
    {
        private readonly plantaiEntities _db;

        public CategoryService()
        {
            _db = new plantaiEntities();
        }

        public List<CategoryDto> GetAll()
        {
            return _db.categories
                .Select(x => new CategoryDto
                {
                    Id = x.id,
                    Name = x.name,
                    Description = x.description
                })
                .ToList();
        }

        public CategoryDto GetById(long id)
        {
            var entity = _db.categories.Find(id);

            if (entity == null)
                return null;

            return new CategoryDto
            {
                Id = entity.id,
                Name = entity.name,
                Description = entity.description
            };
        }

        public CategoryDto Create(CategoryDto dto)
        {
            var entity = new category
            {
                name = dto.Name.Trim(),
                description = dto.Description
            };

            _db.categories.Add(entity);
            _db.SaveChanges();

            dto.Id = entity.id;
            return dto;
        }

        public bool Update(long id, CategoryDto dto)
        {
            var entity = _db.categories.Find(id);

            if (entity == null)
                return false;

            entity.name = dto.Name.Trim();
            entity.description = dto.Description;

            _db.SaveChanges();
            return true;
        }

        public bool Delete(long id)
        {
            var entity = _db.categories.Find(id);

            if (entity == null)
                return false;

            _db.categories.Remove(entity);
            _db.SaveChanges();
            return true;
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}