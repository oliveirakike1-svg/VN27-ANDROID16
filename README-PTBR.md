# VN 27 — projeto Android 16 para compilação na nuvem

Este pacote é um protótipo Android nativo (não é o projeto Unity 3D). Ele prepara uma primeira tela instalável com menu VN 27, lista de 48 seleções e sorteio demonstrativo de 12 grupos.

## Como gerar o APK usando somente o celular
1. Extraia este ZIP.
2. Entre em github.com pelo navegador do celular e crie uma conta, se ainda não tiver.
3. Crie um repositório novo chamado `VN27-Android16`.
4. Envie todos os arquivos e pastas deste projeto para a raiz do repositório, mantendo a pasta `.github/workflows`.
5. Abra a aba **Actions** do repositório.
6. Se aparecer, habilite workflows. Abra **Build VN 27 Android APK** e toque em **Run workflow**.
7. Quando terminar com sucesso, abra a execução e baixe o artefato `VN27-Android16-debug`.
8. Extraia o artefato ZIP e instale `app-debug.apk`. Talvez seja necessário permitir instalação de apps dessa origem nas configurações do Android.

## Configuração
- compileSdk 36
- targetSdk 36 (Android 16)
- minSdk 23
- Java 17
- Gradle 8.11.1
- Android Gradle Plugin 8.10.1

## Limitações honestas
Este APK de teste não é o jogo Unity 3D e não contém partidas jogáveis, modelos 3D, animações, IA, narração ou jogadores/escudos oficiais. É apenas uma base Android inicial para testar o menu e o sorteio de grupos. A Copa do Mundo masculina oficial não acontece em 2027; o torneio aqui é personalizado/fictício. Licenças e direitos devem cobrir os ativos e dados usados.
