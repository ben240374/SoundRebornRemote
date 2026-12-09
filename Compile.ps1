dotnet publish src\SoundRebornRemote.App\SoundRebornRemote.App.csproj -f net10.0-android -c Release `
  -p:AndroidPackageFormats=apk -p:AndroidKeyStore=true `
  -p:AndroidSigningKeyStore='C:\Users\Benoit\Keys\soundreborn.keystore' -p:AndroidSigningKeyAlias=soundreborn `
  -p:AndroidSigningStorePass='NLTpNn7%U@4H9Z7yH%m' -p:AndroidSigningKeyPass='NLTpNn7%U@4H9Z7yH%m'