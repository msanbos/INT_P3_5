using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace GestorTareas.ViewModels;

public partial class TareaViewModel : ObservableObject
{
    [ObservableProperty]
    private string _titulo = string.Empty;

    [ObservableProperty]
    private string _prioridad = "Media";

    [ObservableProperty]
    private DateTimeOffset? _fechaLimite = DateTimeOffset.Now;

    [ObservableProperty]
    private bool _completada;
}