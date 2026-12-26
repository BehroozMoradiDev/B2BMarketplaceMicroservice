using Catalog.Application.Features.Products.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Features.Products.Command
{
    public record CreateProductCommand(string Name, string Description, string SKU, decimal Amount, string Currency) : IRequest<ProductDto>
    { 
    
    }
}
