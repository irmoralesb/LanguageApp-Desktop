using LanguageApp.Desktop.Core.Abstractions;
using LanguageApp.Desktop.Core.Localization;
using LanguageApp.Desktop.Core.Services;
using LanguageApp.Desktop.ViewModels;

namespace LanguageApp.Desktop.Modules.Management.ViewModels;

public sealed partial class LlmSettingsViewModel : LocalizedViewModelBase
{
    private readonly ICurrentProfileContext _profileContext;
    private readonly ILlmSettingsService _llmSettingsService;
    private readonly IChatClientFactory _chatClientFactory;

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _saveText = string.Empty;
    [ObservableProperty] private string _testText = string.Empty;
    [ObservableProperty] private string _providerLabel = string.Empty;
    [ObservableProperty] private string _apiUrlLabel = string.Empty;
    [ObservableProperty] private string _apiKeyLabel = string.Empty;
    [ObservableProperty] private string _modelLabel = string.Empty;
    [ObservableProperty] private string _maxTokensLabel = string.Empty;
    [ObservableProperty] private string _temperatureLabel = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private string _provider = "openai";
    [ObservableProperty] private string _apiBaseUrl = "https://api.openai.com/v1";
    [ObservableProperty] private string _apiKey = string.Empty;
    [ObservableProperty] private string _model = "gpt-4o";
    [ObservableProperty] private int _maxTokens = 1024;
    [ObservableProperty] private double _temperature = 0.7;
    [ObservableProperty] private string _additionalSettingsJson = string.Empty;
    [ObservableProperty] private bool _isBusy;

    public LlmSettingsViewModel(
        ICurrentProfileContext profileContext,
        ILlmSettingsService llmSettingsService,
        IChatClientFactory chatClientFactory,
        ILocalizationService localization) : base(localization)
    {
        _profileContext = profileContext;
        _llmSettingsService = llmSettingsService;
        _chatClientFactory = chatClientFactory;
        _ = LoadAsync();
    }

    protected override void RefreshLocalizedStrings()
    {
        Title = L("Mgmt_LlmSettings");
        SaveText = L("Mgmt_Save");
        TestText = L("Mgmt_TestConnection");
        ProviderLabel = L("Mgmt_Provider");
        ApiUrlLabel = L("Mgmt_ApiUrl");
        ApiKeyLabel = L("Mgmt_ApiKey");
        ModelLabel = L("Mgmt_Model");
        MaxTokensLabel = L("Mgmt_MaxTokens");
        TemperatureLabel = L("Mgmt_Temperature");
    }

    private async Task LoadAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        var settings = await _llmSettingsService.GetForProfileAsync(_profileContext.ProfileId.Value);
        if (settings is null) return;

        Provider = settings.Provider;
        ApiBaseUrl = settings.ApiBaseUrl;
        Model = settings.Model;
        MaxTokens = settings.MaxTokens;
        Temperature = settings.Temperature;
        AdditionalSettingsJson = settings.AdditionalSettingsJson ?? string.Empty;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        IsBusy = true;
        try
        {
            await _llmSettingsService.SaveAsync(_profileContext.ProfileId.Value, new LlmSettingsInput(
                Provider, ApiBaseUrl, ApiKey, Model, MaxTokens, Temperature,
                string.IsNullOrWhiteSpace(AdditionalSettingsJson) ? null : AdditionalSettingsJson));
            ApiKey = string.Empty;
            StatusMessage = L("Mgmt_Status_Saved");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task TestConnectionAsync()
    {
        if (!_profileContext.ProfileId.HasValue) return;

        IsBusy = true;
        try
        {
            await _llmSettingsService.SaveAsync(_profileContext.ProfileId.Value, new LlmSettingsInput(
                Provider, ApiBaseUrl, ApiKey, Model, MaxTokens, Temperature,
                string.IsNullOrWhiteSpace(AdditionalSettingsJson) ? null : AdditionalSettingsJson));

            var ok = await _chatClientFactory.TestConnectionAsync(_profileContext.ProfileId.Value);
            StatusMessage = ok ? L("Mgmt_Status_ConnectionOk") : L("Mgmt_Status_ConnectionFailed");
            ApiKey = string.Empty;
        }
        catch
        {
            StatusMessage = L("Mgmt_Status_ConnectionFailed");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
