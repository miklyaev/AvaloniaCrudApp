using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using DbService.Models;
using DbService.Repositories;
using ReactiveUI;
using Avalonia.Threading;
using Bus;
using Microsoft.EntityFrameworkCore;
using MassTransit;

namespace AvaloniaCrudApp.UI.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly MainLayoutViewModel _mainLayout;
        private readonly MenuViewModel _menu;
        private readonly LearnDbContext _dbContext;
        private readonly IBusService _busService;
        private readonly IBusControl _busControl;

        private string _dbStatus = "Проверка...";
        private string _rabbitMqStatus = "Проверка...";
        private string _dbStatusColor = "Gray";
        private string _rabbitMqStatusColor = "Gray";

        public MainLayoutViewModel MainLayout => _mainLayout;
        public MenuViewModel Menu => _menu;

        public string DbStatus
        {
            get => _dbStatus;
            set => this.RaiseAndSetIfChanged(ref _dbStatus, value);
        }

        public string RabbitMqStatus
        {
            get => _rabbitMqStatus;
            set => this.RaiseAndSetIfChanged(ref _rabbitMqStatus, value);
        }

        public string DbStatusColor
        {
            get => _dbStatusColor;
            set => this.RaiseAndSetIfChanged(ref _dbStatusColor, value);
        }

        public string RabbitMqStatusColor
        {
            get => _rabbitMqStatusColor;
            set => this.RaiseAndSetIfChanged(ref _rabbitMqStatusColor, value);
        }

        public MainWindowViewModel(MainLayoutViewModel mainLayout, MenuViewModel menu, LearnDbContext dbContext, IBusService busService, IBusControl busControl)
        {
            _mainLayout = mainLayout;
            _menu = menu;
            _dbContext = dbContext;
            _busService = busService;
            _busControl = busControl;

            _ = CheckConnectionsAsync();
        }

        private async Task CheckConnectionsAsync()
        {
            // Проверка БД
            try
            {
                var canConnect = await _dbContext.Database.CanConnectAsync();
                if (canConnect)
                {
                    DbStatus = "БД: Подключено";
                    DbStatusColor = "Green";
                }
                else
                {
                    DbStatus = "БД: Не подключено";
                    DbStatusColor = "Red";
                }
            }
            catch
            {
                DbStatus = "БД: Не подключено";
                DbStatusColor = "Red";
            }

            // Проверка RabbitMQ
            try
            {
                // Проверяем здоровье шины
                var health = _busControl.CheckHealth();
                if (health.Status == BusHealthStatus.Healthy)
                {
                    RabbitMqStatus = "RabbitMQ: Подключено";
                    RabbitMqStatusColor = "Green";
                }
                else
                {
                    RabbitMqStatus = "RabbitMQ: Не подключено";
                    RabbitMqStatusColor = "Red";
                }
            }
            catch
            {
                RabbitMqStatus = "RabbitMQ: Не подключено";
                RabbitMqStatusColor = "Red";
            }
        }
    }
}
