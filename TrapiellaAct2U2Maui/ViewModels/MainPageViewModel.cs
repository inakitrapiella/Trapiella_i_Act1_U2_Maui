using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TrapiellaAct2U2Maui.Models;


namespace TrapiellaAct2U2Maui.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Jugador> Jugadores { get; set; }
        public ICommand VerJugadorCommand { get; }

        public MainPageViewModel()
        {
            Jugadores = new ObservableCollection<Jugador>
        {
            new Jugador { Id = 1, Nombre = "Juan Pérez", Posicion = "Ala" },
            new Jugador { Id = 2, Nombre = "Carlos Gómez", Posicion = "Pilar" },
            new Jugador { Id = 3, Nombre = "Luis Díaz", Posicion = "Medio Scrum" }
        };

            VerJugadorCommand = new Command<Jugador>(async jugador =>
            {
                if (jugador == null) return;

                if (jugador.Id <= 0 || string.IsNullOrWhiteSpace(jugador.Nombre))
                    return;

                string route = $"DetailPage?JugadorId={jugador.Id}&JugadorNombre={Uri.EscapeDataString(jugador.Nombre)}&JugadorPosicion={Uri.EscapeDataString(jugador.Posicion)}";

                await Shell.Current.GoToAsync(route);
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}