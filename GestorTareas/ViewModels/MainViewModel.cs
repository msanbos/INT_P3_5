using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace GestorTareas.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // Colección principal con todas las tareas en memoria
    public ObservableCollection<TareaViewModel> Tareas { get; } = new();

    // Colección que se muestra en el ListBox (todas o solo las pendientes)
    public ObservableCollection<TareaViewModel> TareasFiltradas { get; } = new();

    // Opciones para el desplegable de prioridad
    public List<string> Prioridades { get; } = new() { "Alta", "Media", "Baja" };

    // Propiedades del formulario de alta (Binding TwoWay)
    [ObservableProperty]
    private string _nuevoTitulo = string.Empty;

    [ObservableProperty]
    private string _nuevaPrioridad = "Media";

    [ObservableProperty]
    private DateTimeOffset? _nuevaFechaLimite = DateTimeOffset.Now;

    // Selección y filtro
    [ObservableProperty]
    private TareaViewModel? _tareaSeleccionada;

    [ObservableProperty]
    private bool _soloPendientes;

    // Contador
    public int TareasPendientes => Tareas.Count(t => !t.Completada);

    public MainViewModel()
    {
        // Añadimos tareas de ejemplo
        AgregarTareaInterna(new TareaViewModel { Titulo = "Repasar bindings en Avalonia", Prioridad = "Alta", FechaLimite = DateTimeOffset.Now.AddDays(1) });
        AgregarTareaInterna(new TareaViewModel { Titulo = "Entregar práctica 3.5", Prioridad = "Media", FechaLimite = DateTimeOffset.Now.AddDays(2), Completada = true });
    }

    // Se ejecuta automáticamente cuando cambia la casilla "Solo pendientes"
    partial void OnSoloPendientesChanged(bool value) => ActualizarListaYContador();

    private void AgregarTareaInterna(TareaViewModel tarea)
    {
        // Si alguien marca/desmarca el CheckBox dentro de la lista, actualizamos el contador y el filtro
        tarea.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(TareaViewModel.Completada))
                ActualizarListaYContador();
        };

        Tareas.Add(tarea);
        ActualizarListaYContador();
    }

    private void ActualizarListaYContador()
    {
        TareasFiltradas.Clear();
        var lista = SoloPendientes ? Tareas.Where(t => !t.Completada) : Tareas;
        foreach (var t in lista)
            TareasFiltradas.Add(t);

        // Avisamos a la vista de que el contador ha cambiado
        OnPropertyChanged(nameof(TareasPendientes));
    }

    // Comandos RelayCommand
    [RelayCommand]
    private void AnadirTarea()
    {
        if (string.IsNullOrWhiteSpace(NuevoTitulo)) return;

        AgregarTareaInterna(new TareaViewModel
        {
            Titulo = NuevoTitulo.Trim(),
            Prioridad = NuevaPrioridad,
            FechaLimite = NuevaFechaLimite
        });

        // Limpiamos el formulario tras añadir
        NuevoTitulo = string.Empty;
        NuevaPrioridad = "Media";
        NuevaFechaLimite = DateTimeOffset.Now;
    }

    [RelayCommand]
    private void CompletarTarea()
    {
        if (TareaSeleccionada is not null)
        {
            TareaSeleccionada.Completada = !TareaSeleccionada.Completada;
        }
    }

    [RelayCommand]
    private void EliminarTarea()
    {
        if (TareaSeleccionada is not null)
        {
            Tareas.Remove(TareaSeleccionada);
            TareaSeleccionada = null;
            ActualizarListaYContador();
        }
    }
}