# 🔐 Criptografia de Hill

## O que é Criptografia?
A criptografia estuda métodos para codificar uma mensagem de modo que somente
seu destinatário legítimo consiga interpretá-la.

O sistema de Hill foi criado pelo matemático **Lester S. Hill**, em 1929, e foi amplamente utilizado
desde sua origem até meados da **Segunda Guerra Mundial (1939-1945)**.

## 🧮 Como funciona?
A Cifra de Hill é um sistema de **criptografia de chave privada**, ou seja,
a chave de codificação deve ser mantida em sigilo entre o remetente e o destinatário.

O método utiliza conceitos de:
- **Álgebra Linear** — operações com matrizes, independência
linear, base e transformações matriciais
- **Aritmética Modular** — congruência e inverso modular

### Passo a passo:
1. A palavra é convertida em índices numéricos (A=1, B=2... Z=26)
2. Os índices são organizados em uma matriz **M**
3. O usuário define uma matriz chave **C**
4. A multiplicação **C × M** gera a matriz criptografada **M'**
5. Para descriptografar, calcula-se a inversa de **C** e multiplica por **M'**

<img width="1536" height="1024" alt="criptografia_passo_a_passo" src="https://github.com/user-attachments/assets/6916d0ad-4f40-4af8-a4be-7e45d0d8df35" />

## 📖 Sobre o projeto

Implementação da Cifra de Hill em **C#**, desenvolvida como estudo prático dos
conceitos de Álgebra Linear e Aritmética Modular aplicados à criptografia.

### ✨ Funcionalidades
- Validação de entrada (aceita apenas letras, de 1 a 9 letras)
- Conversão de letras em índices numéricos
- Organização automática em matriz quadrada (2x2 ou 3x3)
- Preenchimento com `*` nas células vazias
- Criptografia via multiplicação matricial
- Descriptografia via matriz inversa da chave
- Validação automática da matriz chave
- Menu com orientações sobre como funciona e como escolher uma chave válida
- Exibe palavra criptografada em números e letras

### 🧱 Versão atual: procedural, separada em classes
O projeto foi desenvolvido originalmente **sem os fundamentos da Programação Orientada a Objetos (POO)**.
O código está separado em classes, mas elas funcionam apenas como agrupadores de funções:
os métodos são estáticos, recebem e devolvem dados soltos (como `int[,]` e `string`) e não existem
objetos com estado e comportamento, encapsulamento, herança, polimorfismo ou interfaces.
Em outras palavras, é um programa procedural organizado em arquivos.

| Classe | Responsabilidade |
|---|---|
| `Validacao` | Validação de strings e inteiros |
| `Matrizes` | Operações com matrizes |
| `Operações` | Criptografia e descriptografia |
| `TelaMenu` | Menu e telas de orientação |
| `Program` | Ponto de entrada e fluxo principal |

### 🔄 Refatoração para POO
Esta versão está sendo refatorada para POO **mantendo a mesma lógica e as mesmas regras de negócio**:
o resultado da criptografia e da descriptografia deve continuar igual. O que muda é a forma de organizar o código:

- **Encapsulamento:** os dados ficam dentro dos objetos, protegidos por modificadores de acesso
- **Abstração e polimorfismo:** a cifra passa a ser definida por uma interface
- **Herança:** a matriz chave é uma matriz com uma regra a mais
- **Coesão e baixo acoplamento:** cada classe tem uma única responsabilidade
- **Exceções de domínio:** as regras de validação deixam de depender do console

Esta refatoração é fundamental para eu trabalhar os conceitos de POO na prática e melhorar minhas
habilidades em programação. O processo começa pela modelagem: primeiro o UML, depois o código.

### 🧩 Modelagem UML do projeto refatorado
Os diagramas abaixo são o **UML do projeto refatorado** (Unified Modeling Language) e serão a **base** da implementação
na branch `refactor/poo`. Eles estão divididos em três partes. O menu e a interação com o usuário
ficam no `Program.cs` e, por isso, não aparecem nos diagramas.

**1. Domínio:** as entidades e as regras de negócio (palavra, matrizes, tamanho e aritmética modular).

<img width="1755" height="1240" alt="image" src="https://github.com/user-attachments/assets/87e9ea88-c5d5-466d-9529-366665242c1b" />

**2. Serviços:** a interface da cifra, sua implementação e o codificador de mensagens.

<img width="1755" height="1240" alt="image" src="https://github.com/user-attachments/assets/78457161-dd36-4977-a3ec-aed8452c74e9" />

**3. Exceções de domínio:** os erros de validação e quem os lança.

<img width="1755" height="1240" alt="image" src="https://github.com/user-attachments/assets/033b5bed-964a-4098-8862-d61f2c6712e9" />

| Classe | Papel na proposta |
|---|---|
| `Palavra` | Representa o texto (1 a 9 letras), valida as regras e define o tamanho da matriz |
| `TamanhoMatriz` | Enumeração dos tamanhos suportados (2x2 e 3x3) |
| `Matriz` | Matriz de inteiros com valores privados e multiplicação módulo 26 |
| `MatrizChave` | Matriz que só existe se o determinante tiver inverso módulo 26; calcula determinante e inversa |
| `AritmeticaModular` | Módulo 26, normalização e inverso modular |
| `ICifra` e `CifraHill` | Contrato da cifra e sua implementação (cifrar e decifrar) |
| `CodificadorMensagem` | Conversão entre letras e números, preenchimento com `*` e ordem por colunas |
| `HillException` e derivadas | Erros de palavra, de chave e de tamanho |

### 🌿 Branches
| Branch | Descrição |
|---|---|
| `main` | Versão procedural: código separado em classes estáticas, sem POO |
| `refactor/poo` | Versão refatorada para POO, com a mesma lógica, baseada nos diagramas UML |

## 🛠️ Tecnologias
- C#

## 📚 Status
- ✅ `main` — versão procedural concluída
- ✅ `refactor/poo` — versão orientada a objetos concluída
- ✅ UML do projeto (domínio, serviços e exceções) — concluído
- 🚧 `refactor/arquitetura-hill` — reestruturação das classes conforme o UML em desenvolvimento
