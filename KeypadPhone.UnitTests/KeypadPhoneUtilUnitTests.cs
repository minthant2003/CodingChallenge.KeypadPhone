using KeypadPhone.utils;
using System;
using Xunit;

namespace KeypadPhone.UnitTests
{
    public class KeypadPhoneUtilUnitTests
    {
        [Fact]
        public void OldPhonePad_WhenDifferentKeysArePressed_ReturnsCorrectly()
        {
            string inputText = "7777887337776266#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("SUPERMAN", output);
        }

        [Fact]
        public void OldPhonePad_WhenSameKeysArePressed_ReturnsCorrectly()
        {
            string inputText = "333 3 33#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("FDE", output);
        }

        [Fact]
        public void OldPhonePad_WhenSpaceIsIncluded_ReturnsCorrectly()
        {
            string inputText = "4440260766655599945556668#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("I AM POLYGLOT", output);
        }

        [Fact]
        public void OldPhonePad_WhenSameKeyIsPressedManyTimes_ReturnsCorrectly()
        {
            string inputText = "22222222#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("B", output);
        }

        [Fact]
        public void OldPhonePad_WhenDeleteAtStart_ReturnsCorrectly()
        {
            string inputText = "*7777887337776266#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("SUPERMAN", output);
        }

        [Fact]
        public void OldPhonePad_WhenDeleteAtEnd_ReturnsCorrectly()
        {
            string inputText = "7777887337776266*#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("SUPERMA", output);
        }

        [Fact]
        public void OldPhonePad_WhenDeleteSingleAtMiddle_ReturnsCorrectly()
        {
            string inputText = "777788733*7776266#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("SUPRMAN", output);
        }

        [Fact]
        public void OldPhonePad_WhenDeleteMultiplesAtMiddle_ReturnsCorrectly()
        {
            string inputText = "777788733777****6266#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("SMAN", output);
        }

        [Fact]
        public void OldPhonePad_WhenTuring_ReturnsCorrectly()
        {
            string inputText = "8 88777444666*664#";
            String output = KeypadPhoneUtil.OldPhonePad(inputText);
            Assert.Equal("TURING", output);
        }
    }
}
