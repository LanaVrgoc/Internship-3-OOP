namespace domaci3
{
    internal class Program
    {
        static List<Guest> guests = new List<Guest>();
        static List<Room> rooms = new List<Room>();
        static List<Reservation> reservations = new List<Reservation>();
        static List<Employee> employees = new List<Employee>();
        static List<Shift> shifts = new List<Shift>();

        static void Main()
        {
            AddStartData();

            while (true)
            {
                Console.WriteLine("\n1 - Gosti\n2 - Rezervacije\n3 - Sobe\n4 - Osoblje\n5 - Izlaz iz programa");
                string choice = ReadText("Odabir");

                switch (choice)
                {
                    case "1":
                        GuestMenu(guests);
                        break;
                    case "2":
                        ReservationMenu();
                        break;
                    case "3":
                        RoomMenu();
                        break;
                    case "4":
                        StaffMenu();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }

        static void AddStartData()
        {
            Guest ana = new Guest("Ana", "Anic", 1998, "ana@mail.com", "lozinka1");
            Guest mate = new Guest("Mate", "Matic", 1985, "mate@mail.com", "lozinka2");
            Guest antun = new Guest("Antun", "Tun", 2001, "antun@mail.com", "lozinka3");
            guests.Add(ana);
            guests.Add(mate);
            guests.Add(antun);

            rooms.Add(new Room(101, 1, "Standard", 1, 60));
            rooms.Add(new Room(102, 1, "Standard", 2, 80));
            rooms.Add(new Room(204, 2, "Deluxe", 2, 120));
            rooms.Add(new Room(205, 2, "Deluxe", 3, 140));
            rooms.Add(new Room(301, 3, "Suite", 4, 250));

            DateTime today = DateTime.Today;

            Reservation old = new Reservation(ana, rooms[0], today.AddDays(-10), today.AddDays(-7));
            old.Status = "Završena";
            reservations.Add(old);
            reservations.Add(new Reservation(ana, rooms[2], today.AddDays(20), today.AddDays(23)));
            reservations.Add(new Reservation(ana, rooms[1], today.AddDays(1), today.AddDays(3)));
            reservations.Add(new Reservation(mate, rooms[4], today.AddDays(7), today.AddDays(12)));
            reservations.Add(new Reservation(antun, rooms[3], today.AddDays(14), today.AddDays(15)));

            employees.Add(new Employee("Marko", "Marić", 1990, "Muški", "Recepcionar"));
            employees.Add(new Employee("Iva", "Ivić", 1995, "Ženski", "Sobarica/Sobar"));
            employees.Add(new Employee("Petra", "Perić", 1988, "Ženski", "Sobarica/Sobar"));
            employees.Add(new Employee("Luka", "Lukić", 1985, "Muški", "Kuhar"));

            shifts.Add(new Shift("Jutarnja", today.AddDays(1), new List<Employee>(employees)));

            employees.Add(new Employee("Sara", "Sarić", 1993, "Ženski", "Recepcionar"));
            employees.Add(new Employee("Nina", "Ninić", 1999, "Ženski", "Sobarica/Sobar"));
            employees.Add(new Employee("Josip", "Jurić", 1991, "Muški", "Sobarica/Sobar"));
            employees.Add(new Employee("Tomo", "Tomić", 1980, "Muški", "Kuhar"));
        }

        static string ReadText(string message)
        {
            Console.Write(message + ": ");
            return (Console.ReadLine() ?? "").Trim();
        }

        static int ReadNumber(string message)
        {
            int number;
            while (!int.TryParse(ReadText(message), out number))
            {
                Console.WriteLine("Morate upisati broj.");
            }
            return number;
        }

        static DateTime ReadDate(string message)
        {
            DateTime date;
            while (!DateTime.TryParse(ReadText(message + " (GGGG-MM-DD)"), out date))
            {
                Console.WriteLine("Krivi datum.");
            }
            return date;
        }

        static bool Confirm(string question)
        {
            while (true)
            {
                string answer = ReadText(question + " (y/n)");
                if (answer == "y" || answer == "Y")
                    return true;
                if (answer == "n" || answer == "N")
                    return false;
            }
        }

        static int FindGuest(string email, List<Guest> guests)
        {
            for (int i = 0; i < guests.Count; i++)
            {
                if (guests[i].Email.ToLower() == email.ToLower())
                    return i;
            }
            return -1;
        }

        static void GuestMenu(List<Guest> guests)
        {
            while (true)
            {
                Console.WriteLine("\n1 - Registracija\n2 - Prijava\n3 - Povratak na prethodni izbornik");
                string choice = ReadText("Odabir");

                switch (choice)
                {
                    case "1":
                        Register(guests);
                        break;
                    case "2":
                        Login(guests);
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }

        static void Register(List<Guest> guests)
        {
            string firstName = ReadText("Ime");

            string lastName = ReadText("Prezime");

            int year = ReadNumber("Godina rođenja");
            while (year < 1900 || year > DateTime.Today.Year)
                year = ReadNumber("Kriva godina, godina rođenja");

            string email = ReadText("Email");
            while (!email.Contains("@") || FindGuest(email, guests) != -1)
                email = ReadText("Email je neispravan ili zauzet, email");

            string password = ReadText("Lozinka");
            while (password.Length < 6)
                password = ReadText("Lozinka mora imati barem 6 znakova, lozinka");

            if (Confirm("Želite li se registrirati?"))
            {
                guests.Add(new Guest(firstName, lastName, year, email, password));
                Console.WriteLine("Registracija uspješna.");
            }
            else
            {
                Console.WriteLine("Registracija prekinuta.");
            }
        }

        static void Login(List<Guest> guests)
        {
            while (true)
            {
                string email = ReadText("Email (Enter za povratak)");
                if (email == "")
                    return;

                string password = ReadText("Lozinka");
                int index = FindGuest(email, guests);

                if (index != -1 && guests[index].Password == password)
                {
                    LoggedInMenu(guests[index]);
                    return;
                }

                Console.WriteLine("Krivi unos");
            }
        }

        static void LoggedInMenu(Guest guest)
        {
            while (true)
            {
                Console.WriteLine("\n1 - Moje rezervacije\n2 - Nova rezervacija\n3 - Pretraživanje soba\n4 - Otkazivanje rezervacije\n5 - Povratak na prethodni izbornik");
                string choice = ReadText("Odabir");

                switch (choice)
                {
                    case "1":
                        PrintReservations(guest);
                        break;
                    case "2":
                        NewReservation(guest);
                        break;
                    case "3":
                        SearchRooms();
                        break;
                    case "4":
                        CancelReservation(guest);
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }

        static void PrintReservations(Guest guest)
        {
            foreach (var reservation in reservations)
            {
                if (reservation.Guest == guest)
                {
                    reservation.Print();
                }
            }

        }

        static void NewReservation(Guest guest)
        {
            DateTime checkIn = ReadDate("Datum dolaska");
            DateTime checkOut = ReadDate("Datum odlaska");

            if (checkIn < DateTime.Today || checkOut <= checkIn)
            {
                Console.WriteLine("Krivi datumi.");
                return;
            }

            List<Room> freeRooms = new List<Room>();
            foreach (var room in rooms)
            {
                if (room.IsFree(reservations, checkIn, checkOut))
                {
                    freeRooms.Add(room);
                    room.Print(reservations);
                }
            }

            if (freeRooms.Count == 0)
            {
                Console.WriteLine("Nema slobodnih soba.");
                return;
            }

            int id = ReadNumber("Id sobe ili 0 za povratak");
            if (id == 0)
                return;

            int index = -1;
            for (int i = 0; i < freeRooms.Count; i++)
            {
                if (freeRooms[i].Id == id)
                    index = i;
            }

            if (index == -1)
            {
                Console.WriteLine("soba nije na listi.");
                return;
            }

            Room chosen = freeRooms[index];

            Reservation reservation = new Reservation(guest, chosen, checkIn, checkOut);

            if (Confirm($"Rezervirati sobu {chosen.Number} za {reservation.TotalPrice} eura?"))
            {
                reservations.Add(reservation);
                Console.WriteLine("Rezervacija dodana.");
            }
            else
            {
                Console.WriteLine("Rezervacija prekinuta.");
            }
        }

        static void SearchRooms()
        {
            Console.WriteLine("1 - Po broju sobe\n2 - Po kategoriji");
            string choice = ReadText("Odabir");

            int number = 0;
            string category = "";

            switch (choice)
            {
                case "1":
                    number = ReadNumber("Broj sobe ");
                    break;
                case "2":
                    category = ReadText("Kategorija (Standard, Deluxe, Suite)");
                    break;
                default:
                    Console.WriteLine("Krivi unos");
                    return;
            }

            bool found = false;
            foreach (var room in rooms)
            {
                if ((choice == "1" && room.Number == number) || (choice == "2" && room.Category== category))
                {
                    room.Print(reservations);
                    Console.WriteLine($"Kreirano: {room.CreatedAt} | Zadnja promjena: {room.UpdatedAt}");
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("Nema sobe.");
        }

        static void CancelReservation(Guest guest)
        {
            PrintReservations(guest);

            int id = ReadNumber("Id rezervacije za otkazivanje ilu 0 za povratak");
            if (id == 0)
                return;

            foreach (var r in reservations)
            {
                if (r.Id == id && r.Guest == guest)
                {
                    if (!r.CanCancel())
                    {
                        Console.WriteLine("Ne može se otkazati (mora biti potvrđena i dolazak za više od 48h).");
                    }
                    else if (Confirm("Otkazati rezervaciju?"))
                    {
                        r.Cancel();
                        Console.WriteLine("Rezervacija otkazana.");
                    }
                    else
                    {
                        Console.WriteLine("Otkazivanje prekinuto.");
                    }
                    return;
                }
            }

            Console.WriteLine("Nemate rezervaciju s tim id-om.");
        }


        static void ReservationMenu()
        {
            while (true)
            {
                Console.WriteLine("\n1 - Prikaz svih rezervacija\n2 - Dodavanje rezervacije\n3 - Pretraživanje rezervacija\n4 - Uređivanje rezervacije\n5 - Brisanje rezervacije\n6 - Povratak na prethodni izbornik");
                string choice = ReadText("Odabir");

                switch (choice)
                {
                    case "1":
                        PrintAllReservations();
                        break;
                    case "2":
                        AddReservation();
                        break;
                    case "3":
                        SearchReservations();
                        break;
                    case "4":
                        EditReservation();
                        break;
                    case "5":
                        DeleteReservation();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }

        static void PrintAllReservations()
        {
            if (reservations.Count == 0)
                Console.WriteLine("Nema rezervacija.");

            foreach (var reservation in reservations)
            {
                reservation.Print(true);
            }
        }

        static void AddReservation()
        {
            foreach (var guest in guests)
            {
                Console.WriteLine($"[{guest.Id}] {guest.FirstName} {guest.LastName} | {guest.Email}");
            }

            int id = ReadNumber("Id gosta ili 0 za povratak");
            if (id == 0)
                return;

            foreach (var guest in guests)
            {
                if (guest.Id == id)
                {
                    NewReservation(guest);
                    return;
                }
            }

            Console.WriteLine("Gost nije na listi.");
        }

        static void PrintDetails(Reservation reservation)
        {
            reservation.Print(true);
            Console.WriteLine($"Email gosta: {reservation.Guest.Email}");
            Console.WriteLine($"Kreirano: {reservation.CreatedAt} | Zadnja promjena: {reservation.UpdatedAt}");
        }

        static int FindReservation(int id)
        {
            for (int i = 0; i < reservations.Count; i++)
            {
                if (reservations[i].Id == id)
                    return i;
            }
            return -1;
        }

        static void SearchReservations()
        {
            Console.WriteLine("1 - Po id-u\n2 - Po prezimenu gosta");
            string choice = ReadText("Odabir");

            switch (choice)
            {
                case "1":
                    int index = FindReservation(ReadNumber("Id rezervacije"));
                    if (index == -1)
                        Console.WriteLine("Nema takve rezervacije.");
                    else
                        PrintDetails(reservations[index]);
                    break;
                case "2":
                    string lastName = ReadText("Prezime gosta");
                    bool found = false;
                    foreach (var reservation in reservations)
                    {
                        if (reservation.Guest.LastName.ToLower() == lastName.ToLower())
                        {
                            PrintDetails(reservation);
                            found = true;
                        }
                    }
                    if (!found)
                        Console.WriteLine("Nema rezervacije.");
                    break;
                default:
                    Console.WriteLine("Krivi unos");
                    break;
            }
        }

        static void EditReservation()
        {
            PrintAllReservations();

            int id = ReadNumber("Id rezervacije za uređivanje ili 0 za povratak");
            if (id == 0)
                return;

            int index = FindReservation(id);
            if (index == -1)
            {
                Console.WriteLine("Nema takve rezervacije.");
                return;
            }

            Reservation reservation = reservations[index];
            if (reservation.Status != "Potvrđena")
            {
                Console.WriteLine("Mogu se uređivati samo potvrđene rezervacije.");
                return;
            }

            DateTime checkIn = ReadDate("Novi datum dolaska");
            DateTime checkOut = ReadDate("Novi datum odlaska");

            bool pastCheckIn = checkIn < DateTime.Today && checkIn != reservation.CheckIn;
            if (pastCheckIn || checkOut <= checkIn || checkOut < DateTime.Today)
            {
                Console.WriteLine("Krivi datumi.");
                return;
            }
            List<Reservation> others = new List<Reservation>(reservations);
            others.Remove(reservation);

            if (!reservation.Room.IsFree(others, checkIn, checkOut))
            {
                Console.WriteLine("Soba nije slobodna");
                return;
            }

            double newPrice = (checkOut - checkIn).Days * reservation.Room.Price;

            if (Confirm($"Spremiti promjene? Nova cijena je {newPrice} eura."))
            {
                reservation.ChangeDates(checkIn, checkOut);
                Console.WriteLine("Rezervacija uređena.");
            }
            else
            {
                Console.WriteLine("Uređivanje prekinuto.");
            }
        }

        static void DeleteReservation()
        {
            PrintAllReservations();

            int id = ReadNumber("Id rezervacije za brisanje ili 0 za povratak");
            if (id == 0)
                return;

            int index = FindReservation(id);
            if (index == -1)
            {
                Console.WriteLine("Nema takve rezervacije.");
                return;
            }

            if (!reservations[index].CanDelete())
            {
                Console.WriteLine("Ne može se obrisati (dolazak mora biti za više od 48h i ne smije biti završena).");
                return;
            }

            if (Confirm("Obrisati rezervaciju?"))
            {
                reservations.RemoveAt(index);
                Console.WriteLine("Rezervacija obrisana.");
            }
            else
            {
                Console.WriteLine("Brisanje prekinuto.");
            }
        }

        static void RoomMenu()
        {
            while (true)
            {
                Console.WriteLine("\n1 - Prikaz svih soba\n2 - Dodavanje nove sobe\n3 - Pretraživanje soba\n4 - Brisanje sobe\n5 - Povratak na prethodni izbornik");
                string choice = ReadText("Odabir");

                switch (choice)
                {
                    case "1":
                        PrintAllRooms();
                        break;
                    case "2":
                        AddRoom();
                        break;
                    case "3":
                        SearchRooms();
                        break;
                    case "4":
                        DeleteRoom();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }

        static void PrintAllRooms()
        {
            if (rooms.Count == 0)
                Console.WriteLine("Nema soba.");

            foreach (var room in rooms)
            {
                room.Print(reservations);
            }
        }

        static int FindRoomByNumber(int number)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].Number == number)
                    return i;
            }
            return -1;
        }

        static int FindRoomById(int id)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].Id == id)
                    return i;
            }
            return -1;
        }

        static string ChooseCategory()
        {
            while (true)
            {
                Console.WriteLine("1 - Standard\n2 - Deluxe\n3 - Suite");
                string choice = ReadText("Kategorija");

                switch (choice)
                {
                    case "1":
                        return "Standard";
                    case "2":
                        return "Deluxe";
                    case "3":
                        return "Suite";
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }

        static double ReadPrice()
        {
            double price;
            while (!double.TryParse(ReadText("Cijena noćenja"), out price) || price <= 0)
            {
                Console.WriteLine("Kriva cijena.");
            }
            return price;
        }

        static void AddRoom()
        {
            int number = ReadNumber("Broj sobe");
            while (number <= 0 || FindRoomByNumber(number) != -1)
                number = ReadNumber("Broj je neispravan ili zauzet, broj sobe");

            int floor = ReadNumber("Kat");
            while (floor < 0)
                floor = ReadNumber("Krivi kat, kat");

            string category = ChooseCategory();

            int capacity = ReadNumber("Kapacitet");
            while (capacity < 1)
                capacity = ReadNumber("Krivi kapacitet, kapacitet");

            double price = ReadPrice();

            if (Confirm($"Dodati sobu {number}?"))
            {
                rooms.Add(new Room(number, floor, category, capacity, price));
                Console.WriteLine("Soba dodana.");
            }
            else
            {
                Console.WriteLine("Dodavanje prekinuto.");
            }
        }

        static void DeleteRoom()
        {
            PrintAllRooms();

            Console.WriteLine("1 - Po id-u\n2 - Po broju sobe");
            string choice = ReadText("Odabir");
            int index;

            switch (choice)
            {
                case "1":
                    index = FindRoomById(ReadNumber("Id sobe"));
                    break;
                case "2":
                    index = FindRoomByNumber(ReadNumber("Broj sobe"));
                    break;
                default:
                    Console.WriteLine("Krivi unos");
                    return;
            }

            if (index == -1)
            {
                Console.WriteLine("Nema takve sobe.");
                return;
            }

            Room room = rooms[index];

            foreach (var reservation in reservations)
            {
                if (reservation.Room == room && reservation.Status == "Potvrđena")
                {
                    Console.WriteLine("Soba ima aktivnu rezervaciju i ne može se obrisati.");
                    return;
                }
            }

            if (Confirm($"Obrisati sobu {room.Number}?"))
            {
                rooms.RemoveAt(index);
                Console.WriteLine("Soba obrisana.");
            }
            else
            {
                Console.WriteLine("Brisanje prekinuto.");
            }
        }

        static void StaffMenu()
        {
            while (true)
            {
                Console.WriteLine("\n1 - Prikaz svih smjena\n2 - Kreiranje nove smjene\n3 - Dodavanje zaposlenika\n4 - Povratak na prethodni izbornik");
                string choice = ReadText("Odabir");

                switch (choice)
                {
                    case "1":
                        PrintShifts();
                        break;
                    case "2":
                        CreateShift();
                        break;
                    case "3":
                        AddEmployee();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
        }

        static void PrintShifts()
        {
            if (shifts.Count == 0)
                Console.WriteLine("Nema smjena.");

            foreach (var shift in shifts)
            {
                shift.Print();
            }
        }
        static List<Employee> FreeEmployees(string position)
        {
            List<Employee> free = new List<Employee>();

            foreach (var employee in employees)
            {
                bool taken = false;
                foreach (var shift in shifts)
                {
                    if (shift.Members.Contains(employee))
                        taken = true;
                }

                if (employee.Position == position && !taken)
                    free.Add(employee);
            }

            return free;
        }
        static bool ChooseEmployee(string position, List<Employee> members)
        {
            List<Employee> free = FreeEmployees(position);

            Console.WriteLine($"\nDostupni ({position}):");
            foreach (var employee in free)
            {
                if (!members.Contains(employee))
                    Console.WriteLine($"[{employee.Id}] {employee.FirstName} {employee.LastName} ({employee.BirthYear})");
            }

            while (true)
            {
                int id = ReadNumber("Id zaposlenika ili 0 za povratak");
                if (id == 0)
                    return false;

                foreach (var employee in free)
                {
                    if (employee.Id == id && !members.Contains(employee))
                    {
                        members.Add(employee);
                        return true;
                    }
                }

                Console.WriteLine("Zaposlenik nije na listi.");
            }
        }

        static void CreateShift()
        {
            if (FreeEmployees("Recepcionar").Count < 1 || FreeEmployees("Sobarica/Sobar").Count < 2 || FreeEmployees("Kuhar").Count < 1)
            {
                Console.WriteLine("Nema dovoljno slobodnih zaposlenika.");
                return;
            }

            string name = ReadText("Naziv smjene");
            while (name == "")
                name = ReadText("Naziv smjene");

            DateTime date = ReadDate("Datum smjene");
            if (date < DateTime.Today)
            {
                Console.WriteLine("Datum ne može biti u prošlosti.");
                return;
            }

            List<Employee> members = new List<Employee>();

            if (!ChooseEmployee("Recepcionar", members))
                return;
            if (!ChooseEmployee("Sobarica/Sobar", members))
                return;
            if (!ChooseEmployee("Sobarica/Sobar", members))
                return;
            if (!ChooseEmployee("Kuhar", members))
                return;

            if (Confirm($"Kreirati smjenu {name}?"))
            {
                shifts.Add(new Shift(name, date, members));
                Console.WriteLine("Smjena kreirana.");
            }
            else
            {
                Console.WriteLine("Kreiranje prekinuto.");
            }
        }

        static void AddEmployee()
        {
            string firstName = ReadText("Ime");
            while (firstName == "")
                firstName = ReadText("Ime");

            string lastName = ReadText("Prezime");
            while (lastName == "")
                lastName = ReadText("Prezime");

            int year = ReadNumber("Godina rođenja");
            while (year < 1900 || year > DateTime.Today.Year)
                year = ReadNumber("Kriva godina, godina rođenja");

            string gender = "";
            while (gender == "")
            {
                Console.WriteLine("1 - Muški\n2 - Ženski");
                string choice = ReadText("Spol");
                if (choice == "1")
                    gender = "Muški";
                else if (choice == "2")
                    gender = "Ženski";
            }

            string position = "";
            while (position == "")
            {
                Console.WriteLine("1 - Recepcionar\n2 - Sobarica/Sobar\n3 - Kuhar");
                string choice = ReadText("Pozicija");
                if (choice == "1")
                    position = "Recepcionar";
                else if (choice == "2")
                    position = "Sobarica/Sobar";
                else if (choice == "3")
                    position = "Kuhar";
            }

            if (Confirm($"Dodati zaposlenika {firstName} {lastName}?"))
            {
                employees.Add(new Employee(firstName, lastName, year, gender, position));
                Console.WriteLine("Zaposlenik dodan.");
            }
            else
            {
                Console.WriteLine("Dodavanje prekinuto.");
            }
        }



    }
}