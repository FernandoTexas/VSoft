using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappings
{
    public class MapperHelper
    {
        private readonly IMapper _mapper;
        public MapperHelper(IMapper mapper) => _mapper = mapper;
        
        public TDestination Map<TSource, TDestination>(TSource source)
            => _mapper.Map<TSource, TDestination>(source);
        
        public TDestination Map<TDestination>(object source)
            => _mapper.Map<TDestination>(source);

    }
}
