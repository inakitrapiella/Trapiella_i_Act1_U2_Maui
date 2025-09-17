using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TrapiellaAct2U2Maui.ViewModels
{
    [QueryProperty(nameof(JugadorId), "JugadorId")]
    [QueryProperty(nameof(JugadorNombre), "JugadorNombre")]
    [QueryProperty(nameof(JugadorPosicion), "JugadorPosicion")]
    public class DetailPageViewModel : INotifyPropertyChanged
    {
        private int jugadorId;
        public int JugadorId
        {
            get => jugadorId;
            set
            {
                if (value <= 0)
                {
                    jugadorId = 0;
                }

                jugadorId = value;
                OnPropertyChanged();
            }
        }

        private string jugadorNombre;
        public string JugadorNombre
        {
            get => jugadorNombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    jugadorNombre = "Nombre invalido";
                }
                jugadorNombre = value;
                OnPropertyChanged();
            }
        }

        private string jugadorPosicion;
        public string JugadorPosicion
        {
            get => jugadorPosicion;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    jugadorPosicion = "Posicion invalida";
                }
                jugadorPosicion = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
