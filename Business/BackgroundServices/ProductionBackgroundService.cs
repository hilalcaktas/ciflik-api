using Business.Abstract;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.BackgroundServices
{
    public class ProductionBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ProductionBackgroundService> _logger;

        public ProductionBackgroundService(IServiceScopeFactory scopeFactory, ILogger<ProductionBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ProductionBackgroundService started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
                    await productService.ProduceProductsAsync();

                    var db = scope.ServiceProvider.GetRequiredService<FarmDbContext>();
                    var deadAnimals = await db.Animals
                        .Where(a => a.IsAlive && a.ExpiresAt <= DateTime.UtcNow)
                        .ToListAsync();
                    foreach (var animal in deadAnimals)
                        animal.IsAlive = false;
                    await db.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in ProductionBackgroundService");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

            _logger.LogInformation("ProductionBackgroundService stopped");
        }
    }
}
