using cv8;


void writeContact(StreamWriter sw, Contact contact)
{
    try
    {
        sw.WriteLine(contact.ToString());
    }
    catch (Exception e)
    {
        Console.WriteLine(e);
        throw;
    }
}


void writeContacts(String filePath, List<Contact> contacts)
{
    using (StreamWriter sw = new StreamWriter(filePath))
    {
        foreach (var contact in contacts)
        {
            writeContact(sw, contact);
        }
    }
    
}

void binaryWriteContact(BinaryWriter bw, Contact contact)
{
    try
    {
        bw.Write(contact.Name);
        bw.Write(contact.Age ?? -1);
        bw.Write(contact.Email);
        bw.Write(contact.Weight);
        bw.Write(contact.IsAlive);
    }
    catch (Exception e)
    {
        Console.WriteLine(e);
        throw;
    }
}


void binaryWriteContacts(FileStream fs, List<Contact> contacts)
{
    using (BinaryWriter bw = new BinaryWriter(fs))
    {
        if (contacts == null)
        {
            bw.Write(-1);
            return;
        }
        bw.Write(contacts.Count);
        
        foreach (var contact in contacts)
        {
            binaryWriteContact(bw, contact);
        }
    }
    
}

Contact? readContact(StreamReader sr)
{
    String? line = sr.ReadLine();

    if (line == null)
    {
        return null;
    }

    String[] contactInfo = line.Split(',');

    return new Contact(contactInfo[0],
        (contactInfo[1] != "")?(Convert.ToInt32(contactInfo[1])):null,
        contactInfo[2],
        Convert.ToDouble(contactInfo[3]), 
        Convert.ToBoolean(contactInfo[4]));
}




List<Contact> readContacts(String filePath)
{
    StreamReader sr = new StreamReader(filePath);

    List<Contact> contacts = new List<Contact>();
    
    Contact contact;
    do
    {
        contact = readContact(sr);
        if (contact != null)
        {
            contacts.Add(contact);
        }

    } while (contact != null);

    return contacts;
}

Contact? binaryReadContact(BinaryReader br)
{
    Contact tmp = new Contact(
        br.ReadString(),
        br.ReadInt32(),
        br.ReadString(),
        br.ReadDouble(),
        br.ReadBoolean()
    );
    return tmp;
}




List<Contact> binaryReadContacts(FileStream fs)
{
    BinaryReader br = new BinaryReader(fs);

    List<Contact> contacts = new List<Contact>();
    
    Contact? contact;

    int recordCount = br.ReadInt32();

    for (int i = 0; i < recordCount; i++)
    {
        binaryReadContact(br);
    }

    return contacts;
}


List<Contact> contacts = new List<Contact>()
{
    new Contact() { Name = "Jan", Age = 30, Email = "jan.csharp@vsb.cz", Weight = 85.6, IsAlive = true },
    new Contact() { Name = "Tereza", Age = 89, Email = "tereza.csharp@vsb.cz", Weight = 61, IsAlive = false },
    new Contact() { Name = "Karel", Age = null, Email = "karel.csharp@vsb.cz", Weight = 102.5, IsAlive = true },
    new Contact() { Name = "Tomáš", Age = 14, Email = "tomas.csharp@vsb.cz", Weight = 45, IsAlive = true },
};

try
{
    writeContacts("/home/standa/RiderProjects/skola/cv8/cv8/files/contacts.txt",contacts);

    List<Contact> contacts2 = readContacts("/home/standa/RiderProjects/skola/cv8/cv8/files/contacts.txt");

    FileStream fs = File.Open("/home/standa/RiderProjects/skola/cv8/cv8/files/contacts.bin",FileMode.Create);
    
    binaryWriteContacts(fs, contacts);
    
    fs.Close();

    fs = File.Open("/home/standa/RiderProjects/skola/cv8/cv8/files/contacts.bin",FileMode.Open);
    
    
    binaryReadContacts(fs);
    
    fs.Close();

}
catch (Exception e)
{
    Console.WriteLine(e);
    throw;
}