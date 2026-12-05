using AspNetCoreTemplate.Application.Contract.Common.Application;
using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Application.Contract.Uow;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Common
{
    public abstract class ApplicationService
        : IApplicationService,
          IScopedDependency
    {
        protected IMapper ObjectMapper { get; private set; } = null!;

        protected IUnitOfWork UnitOfWork { get; private set; } = null!;

        internal void Initialize(
            IMapper objectMapper,
            IUnitOfWork unitOfWork)
        {
            ObjectMapper = objectMapper;
            UnitOfWork = unitOfWork;
        }
    }
}
