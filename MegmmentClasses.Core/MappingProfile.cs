using AutoMapper;
using MegmmentClasses.Core.DTOs;
using MegmmentClasses.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course,CourseDTO>().ReverseMap();
            CreateMap<Student,StudentDTO>().ReverseMap();
            CreateMap<Teacher,TeacherDTO>().ReverseMap();
        }
    }
}
