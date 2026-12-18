using System.Collections.ObjectModel;
using AtlasFlow.Drawables;
using AtlasFlow.Models;
using AtlasFlow.Pins;
using AtlasFlow.Services;

namespace AtlasFlow.Views;

// Main screen displaying the interactive map, search bar, and country list
public partial class MainPage : ContentPage
{
    private readonly CountryService _countryService;
    private readonly WorldMapDrawables _worldMapDrawables = new WorldMapDrawables();

    // Master list of all loaded countries
    private List<Country> _allCountries = new List<Country>();

    // Observable list shown in the CollectionView
    public ObservableCollection<Country> DisplayedCountries { get; set; } = new ObservableCollection<Country>();

    // Pan and zoom tracking state
    private PointF _lastPanPoint;
    private bool _isPanning = false;
    private float _startScale = 1.0f;

    public MainPage(CountryService countryService)
    {
        InitializeComponent();

        _countryService = countryService;
        WorldMapGraphicsView.Drawable = _worldMapDrawables;
        CountriesCollectionView.ItemsSource = DisplayedCountries;
    }

    // Switches between wide split layout (Windows) and stacked layout (Android)
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (width <= 0)
            return;

        if (width >= 800)
        {
            RootGrid.ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(new GridLength(2, GridUnitType.Star)),
                new ColumnDefinition(new GridLength(1, GridUnitType.Star))
            };
            RootGrid.RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition(GridLength.Star)
            };
            Grid.SetRow(MapContainerGrid, 0);
            Grid.SetColumn(MapContainerGrid, 0);
            Grid.SetRow(SidePanel, 0);
            Grid.SetColumn(SidePanel, 1);
            SidePanel.MaximumHeightRequest = 4000;
        }
        else
        {
            RootGrid.ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(GridLength.Star)
            };
            RootGrid.RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto)
            };
            Grid.SetRow(MapContainerGrid, 0);
            Grid.SetColumn(MapContainerGrid, 0);
            Grid.SetRow(SidePanel, 1);
            Grid.SetColumn(SidePanel, 0);
            SidePanel.MaximumHeightRequest = 300;
        }
    }

    // Loads country data when the page first appears
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_allCountries.Count == 0)
        {
            await LoadCountriesAsync();
        }
    }

    // Populates the list and places pins on the map canvas
    private async Task LoadCountriesAsync()
    {
        try
        {
            IReadOnlyList<Country> countries = await _countryService.GetCountriesAsync();
            _allCountries = countries.ToList();

            DisplayedCountries.Clear();
            _worldMapDrawables.Pins.Clear();

            foreach (Country country in _allCountries)
            {
                DisplayedCountries.Add(country);

                if (country.Latitude != 0.0 || country.Longitude != 0.0)
                {
                    _worldMapDrawables.Pins.Add(new CountryPin(
                        country.Code,
                        country.Name,
                        country.Latitude,
                        country.Longitude));
                }
            }

            WorldMapGraphicsView.Invalidate();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading countries: {ex.Message}");
        }
    }

    // Filters countries by name, capital, or region as the user types
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string query = (e.NewTextValue ?? string.Empty).Trim();

        IEnumerable<Country> filtered = string.IsNullOrWhiteSpace(query)
            ? _allCountries
            : _allCountries.Where(c =>
                c.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                c.Capital.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                c.Region.Contains(query, StringComparison.OrdinalIgnoreCase));

        DisplayedCountries.Clear();
        foreach (Country item in filtered)
        {
            DisplayedCountries.Add(item);
        }
    }

    // Updates the selected country when an item is chosen in the CollectionView
    private void OnCountrySelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Country selected)
        {
            SelectCountry(selected);
        }
    }

    // Checks if a pin was tapped/clicked, otherwise starts map panning
    private void OnMapStartInteraction(object sender, TouchEventArgs e)
    {
        if (e.Touches.Length == 0)
            return;

        PointF touchPoint = e.Touches[0];
        RectF bounds = new RectF(0, 0, (float)WorldMapGraphicsView.Width, (float)WorldMapGraphicsView.Height);

        CountryPin? tappedPin = _worldMapDrawables.FindPinAtPoint(touchPoint, bounds);
        if (tappedPin is not null)
        {
            Country? matchedCountry = _allCountries.FirstOrDefault(c =>
                string.Equals(c.Code, tappedPin.Code, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c.Name, tappedPin.Name, StringComparison.OrdinalIgnoreCase));

            if (matchedCountry is not null)
            {
                SelectCountry(matchedCountry);
                return;
            }
        }

        _lastPanPoint = touchPoint;
        _isPanning = true;
    }

    // Moves the map as the pointer or finger drags
    private void OnMapDragInteraction(object sender, TouchEventArgs e)
    {
        if (!_isPanning || e.Touches.Length == 0)
            return;

        PointF currentPoint = e.Touches[0];
        _worldMapDrawables.OffsetX += currentPoint.X - _lastPanPoint.X;
        _worldMapDrawables.OffsetY += currentPoint.Y - _lastPanPoint.Y;
        _lastPanPoint = currentPoint;

        WorldMapGraphicsView.Invalidate();
    }

    // Stops panning when touch/click ends
    private void OnMapEndInteraction(object sender, TouchEventArgs e)
    {
        _isPanning = false;
    }

    // Adjusts map zoom level during pinch gestures
    private void OnMapPinchUpdated(object sender, PinchGestureUpdatedEventArgs e)
    {
        if (e.Status == GestureStatus.Started)
        {
            _startScale = _worldMapDrawables.Scale;
        }
        else if (e.Status == GestureStatus.Running)
        {
            float updatedScale = _startScale * (float)e.Scale;
            _worldMapDrawables.Scale = Math.Clamp(updatedScale, 1.0f, 6.0f);
            WorldMapGraphicsView.Invalidate();
        }
    }

    // Resets zoom and pan back to default
    private void OnResetViewClicked(object sender, EventArgs e)
    {
        _worldMapDrawables.Scale = 1.0f;
        _worldMapDrawables.OffsetX = 0f;
        _worldMapDrawables.OffsetY = 0f;
        WorldMapGraphicsView.Invalidate();
    }

    // Highlights the selected country pin and updates the summary label
    private void SelectCountry(Country country)
    {
        _worldMapDrawables.SelectedCountryCode = country.Code;
        WorldMapGraphicsView.Invalidate();

        SelectedFlagLabel.Text = string.IsNullOrWhiteSpace(country.Flag) ? "🏳️" : country.Flag;
        SelectedCountryNameLabel.Text = country.Name;
        SelectedCountrySubLabel.Text = $"Capital: {country.Capital}  •  Region: {country.Region}  •  Pop: {country.Population:N0}";
    }
}