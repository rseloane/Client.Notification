using AutoMapper;
using Client.Library.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library.Profiles
{
    public class ClientProfile : Profile
    {
        public ClientProfile()
        {
            CreateMap<CreateClientDto, Users>().ReverseMap();
        }
    }
}
