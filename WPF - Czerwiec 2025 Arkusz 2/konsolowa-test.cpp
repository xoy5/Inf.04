#include "pch.h"
#include "CppUnitTest.h"
#include <string>
#include "../czerwiec2025-szyfrowanie-konsolowa/czerwiec2025-szyfrowanie-konsolowa.cpp"

using namespace Microsoft::VisualStudio::CppUnitTestFramework;

namespace czerwiec2025szyfrowaniekosnolowatest
{
	TEST_CLASS(czerwiec2025szyfrowaniekosnolowatest)
	{
	public:
		
		TEST_METHOD(NrTestu1)
		{
			SzyfrCezara sc("abc", 3);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "def";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}
		TEST_METHOD(NrTestu2)
		{
			SzyfrCezara sc("xyz", 3);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "abc";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}
		TEST_METHOD(NrTestu3)
		{
			SzyfrCezara sc("def", -3);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "abc";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}
		TEST_METHOD(NrTestu4)
		{
			SzyfrCezara sc("abc", 29);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "def";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}
		TEST_METHOD(NrTestu5)
		{
			SzyfrCezara sc("ab cd", 2);
			std::string wynik = sc.GetTekstZaszyfrowany();
			std::string oczekiwanaWartosc = "cd ef";
			Assert::AreEqual(oczekiwanaWartosc, wynik);
		}
	};
}
