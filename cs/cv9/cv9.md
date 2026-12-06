# Cvičení 9

Stáhněte si připravený projekt:  
https://csharp.janjanousek.cz/cv9/source.zip

## 1. JsonSerializer

- Serializujte předpřipraveného zákazníka pomocí třídy **JsonSerializer** do souboru.
- Deserializujte zákazníka ze souboru pomocí třídy **JsonSerializer**.
- Zařiďte, aby se vlastnost `Email` serializovala pod názvem `ContactEmail`.
- Zařiďte, aby se vlastnost `Weight` neserializovala.
- Upravte nastavení serializace a deserializace tak, aby:
  - názvy vlastností byly ve formátu **camelCase** (https://en.wikipedia.org/wiki/Camel_case),
  - při deserializaci nezáleželo na velikosti písmen v názvech vlastností,
  - byl použit encoder `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`.

## 2. XmlSerializer

- Serializujte předpřipraveného zákazníka pomocí třídy **XmlSerializer** do souboru.
- Deserializujte zákazníka ze souboru pomocí třídy **XmlSerializer**.
- Zařiďte, aby se vlastnost `Email` serializovala pod názvem `ContactEmail`.
- Zařiďte, aby se vlastnost `Weight` neserializovala.
- Zařiďte, aby se vlastnost `IsAlive` serializovala jako XML atribut.

## 3. Dictionary

- Implementujte metodu, které se předá text a která vrátí nejčastěji se vyskytující slovo v tomto textu.
- Upravte metodu tak, aby navíc vypsala do konzole všechna nalezená slova a jejich četnosti.

## 4. Deserializace JSON a XML

Vyzkoušejte si deserializaci dat z JSON a XML dokumentů do vlastních C# tříd.

**a) JSON**

Vytvořte odpovídající C# třídy a pomocí `JsonSerializer` deserializujte následující JSON do objektů.

```json
{
  "name": "Jan Novak",
  "age": 25,
  "address": {
    "city": "Ostrava",
    "street": "Hlavni 15"
  },
  "skills": [
    "C#",
    "SQL",
    "JavaScript"
  ]
}
```



**b) XML**

Vytvořte odpovídající C# třídy a pomocí `XmlSerializer` deserializujte následující XML do objektů.

```xml
<Person>
    <Name>Jan Novak</Name>
    <Age>25</Age>
    <Address>
        <City>Ostrava</City>
        <Street>Hlavni 15</Street>
    </Address>
    <Contacts>
        <Contact>
            <Email>jan@example.com</Email>
            <Phone>123456789</Phone>
        </Contact>
        <Contact>
            <Email>petr@example.com</Email>
            <Phone>987654321</Phone>
        </Contact>
    </Contacts>
</Person>
```
