# Controle de Frota - Projeto Transporte (Pilha)

Sistema simples em C# para controle de frota de vans entre aeroportos utilizando estrutura de dados **Pilha (`Stack<Veiculo>`)** para representar cada garagem.

## Diagrama de Classes

```mermaid
classDiagram
    class Veiculo {
        +int Id
        +string Placa
        +int Lotacao
        +int PassageirosTransportados
        +Veiculo(int id, string placa, int lotacao)
        +ToString() string
    }

    class Garagem {
        +int Id
        +string Local
        +Stack~Veiculo~ Veiculos
        +Garagem(int id, string local)
        +Estacionar(Veiculo v) void
        +Sair() Veiculo
        +QtdeVeiculos() int
        +PotencialTransporte() int
        +ToString() string
    }

    class Viagem {
        +Garagem Origem
        +Garagem Destino
        +Veiculo Veiculo
        +int Passageiros
        +Viagem(Garagem origem, Garagem destino, Veiculo veiculo)
        +ToString() string
    }

    class Frota {
        +List~Veiculo~ Veiculos
        +List~Garagem~ Garagens
        +List~Viagem~ Viagens
        +bool JornadaAtiva
        +BuscarGaragem(int id) Garagem
        +CadastrarVeiculo(Veiculo v) void
        +CadastrarGaragem(Garagem g) void
        +IniciarJornada() void
        +EncerrarJornada() void
        +LiberarViagem(int idOrigem, int idDestino) bool
    }

    Garagem "1" *-- "0..*" Veiculo : pilha (Stack)
    Viagem "*" --> "1" Garagem : Origem
    Viagem "*" --> "1" Garagem : Destino
    Viagem "*" --> "1" Veiculo : Veiculo
    Frota "1" *-- "0..*" Veiculo
    Frota "1" *-- "0..*" Garagem
    Frota "1" *-- "0..*" Viagem
```

## Funcionalidades do Seletor

- `0` - Finalizar
- `1` - Cadastrar veículo (apenas com jornada encerrada)
- `2` - Cadastrar garagem (apenas com jornada encerrada)
- `3` - Iniciar jornada (distribui as vans alternadamente entre as garagens)
- `4` - Encerrar jornada (exibe passageiros por veículo e limpa as viagens anteriores)
- `5` - Liberar viagem de uma origem para um destino
- `6` - Listar veículos em determinada garagem (quantidade e potencial de transporte)
- `7` - Informar quantidade de viagens efetuadas de uma origem para um destino
- `8` - Listar viagens efetuadas de uma origem para um destino
- `9` - Informar quantidade de passageiros transportados de uma origem para um destino
