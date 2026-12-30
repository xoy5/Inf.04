#include "pch.h"
#include "CppUnitTest.h"
#include <string>
#include "../AplikacjaKonsolowa/AplikacjaKonsolowa.cpp"

using namespace Microsoft::VisualStudio::CppUnitTestFramework;

namespace AplikacjaKonsolowaTest
{
	TEST_CLASS(czerwiec2025szyfrowaniekosnolowatest)
	{
	public:
		
		TEST_METHOD(DanePodstawowe)
		{
			SzyfrCezara sc("abc", 3);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "def";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}

		TEST_METHOD(Zawijanie)
		{
			SzyfrCezara sc("xyz", 3);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "abc";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}

		TEST_METHOD(Odszyfrowanie)
		{
			SzyfrCezara sc("def", -3);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "abc";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}

		TEST_METHOD(KluczWiekszyNizDlugoscAlfabetu)
		{
			SzyfrCezara sc("abc", 29);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "def";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}

		TEST_METHOD(SpacjaWTekscie)
		{
			SzyfrCezara sc("ab cd", 2);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "cd ef";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}
	};
}
