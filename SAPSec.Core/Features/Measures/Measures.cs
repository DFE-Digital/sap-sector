namespace SAPSec.Core.Features.Measures;

public static class Measures
{
    public static class Primary
    {
        public static class Ks2ExpectedRwm
        {
            public const string Key = "expected-rwm";
            public const string Name = "Meeting expected standard in reading, writing and maths";

            public static class Filters
            {
                public static class Subject
                {
                    public const string Key = $"{Ks2ExpectedRwm.Key}-subject";
                    public const string Name = "Subject";

                    public static class Values
                    {
                        public const string ReadingWritingMaths = "rwm";
                        public const string Reading = "r";
                        public const string Writing = "w";
                        public const string Maths = "m";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(ReadingWritingMaths, "Reading, writing and maths"),
                            new(Reading, "Reading"),
                            new(Writing, "Writing"),
                            new(Maths, "Maths"),
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks2ExpectedRwm.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks2HigherRwm
        {
            public const string Key = "higher-rwm";
            public const string Name = "Achieved a higher standard in reading, writing and maths";

            public static class Filters
            {
                public static class Subject
                {
                    public const string Key = $"{Ks2HigherRwm.Key}-subject";
                    public const string Name = "Subject";

                    public static class Values
                    {
                        public const string ReadingWritingMaths = "rwm";
                        public const string Reading = "r";
                        public const string Writing = "w";
                        public const string Maths = "m";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(ReadingWritingMaths, "Reading, writing and maths"),
                            new(Reading, "Reading"),
                            new(Writing, "Writing"),
                            new(Maths, "Maths"),
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks2HigherRwm.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks2ReadingScore
        {
            public const string Key = "reading-score";
            public const string Name = "Average scaled score in reading";

            public static class Filters
            {
                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks2ReadingScore.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks2MathsScore
        {
            public const string Key = "maths-score";
            public const string Name = "Average scaled score in maths";

            public static class Filters
            {
                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks2MathsScore.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks2ExpectedGps
        {
            public const string Key = "expected-gps";
            public const string Name = "Meeting expected standard in grammar, punctuation and spelling";

            public static class Filters
            {
                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks2ExpectedGps.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks2HigherGps
        {
            public const string Key = "higher-gps";
            public const string Name = "Achieved a higher standard in grammar, punctuation and spelling";

            public static class Filters
            {
                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks2HigherGps.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks2Progress
        {
            public const string Key = "progress";
            public const string Name = "Progress scores in reading, writing and maths";

            public static class Filters
            {
                public static class Subject
                {
                    public const string Key = $"{Ks2Progress.Key}-subject";
                    public const string Name = "Subject";

                    public static class Values
                    {
                        public const string Reading = "r";
                        public const string Writing = "w";
                        public const string Maths = "m";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Reading, "Reading"),
                            new(Writing, "Writing"),
                            new(Maths, "Maths"),
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks2Progress.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";
                        public const string HighPriorAttainment = "hpa";
                        public const string MediumPriorAttainment = "mpa";
                        public const string LowPriorAttainment = "lpa";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                            new(HighPriorAttainment, "Pupils with high prior attainment"),
                            new(MediumPriorAttainment, "Pupils with medium prior attainment"),
                            new(LowPriorAttainment, "Pupils with low prior attainment"),
                        ];
                    }
                }
            }
        }
    }

    public static class Secondary
    {
        public static class Ks4Attainment8
        {
            public const string Key = "attainment8";
            public const string Name = "Attainment 8";

            public static class Filters
            {
                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4Attainment8.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks4EnglishMaths
        {
            public const string Key = "eng-maths";
            public const string Name = "Grade achieved in English and maths GCSEs";

            public static class Filters
            {
                public static class Grade
                {
                    public const string Key = $"{Ks4EnglishMaths.Key}-grade";
                    public const string Name = "Grade";

                    public static class Values
                    {
                        public const string Grade4AndAbove = "4";
                        public const string Grade5AndAbove = "5";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Grade4AndAbove, "Grade 4 and above"),
                            new(Grade5AndAbove, "Grade 5 and above")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4EnglishMaths.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks4Destinations
        {
            public const string Key = "destinations";
            public const string Name = "Staying in education or entering employment";

            public static class Filters
            {
                public static class Destination
                {
                    public const string Key = $"{Ks4Destinations.Key}-dest";
                    public const string Name = "Destination";

                    public static class Values
                    {
                        public const string AllDestinations = "all";
                        public const string Education = "ed";
                        public const string Apprenticeships = "app";
                        public const string Employment = "emp";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllDestinations, "All destinations"),
                            new(Education, "Education"),
                            new(Apprenticeships, "Apprenticeships"),
                            new(Employment, "Employment")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4Destinations.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                        ];
                    }
                }
            }
        }

        public static class Ks4EnglishLanguage
        {
            public const string Key = "eng-lang";
            public const string Name = "English language";

            public static class Filters
            {
                public static class Grade
                {
                    public const string Key = $"{Ks4EnglishLanguage.Key}-grade";
                    public const string Name = "Grade";

                    public static class Values
                    {
                        public const string Grade4AndAbove = "4";
                        public const string Grade5AndAbove = "5";
                        public const string Grade7AndAbove = "7";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Grade4AndAbove, "Grade 4 and above"),
                            new(Grade5AndAbove, "Grade 5 and above"),
                            new(Grade7AndAbove, "Grade 7 and above")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4EnglishLanguage.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks4EnglishLiterature
        {
            public const string Key = "eng-lit";
            public const string Name = "English literature";

            public static class Filters
            {
                public static class Grade
                {
                    public const string Key = $"{Ks4EnglishLiterature.Key}-grade";
                    public const string Name = "Grade";

                    public static class Values
                    {
                        public const string Grade4AndAbove = "4";
                        public const string Grade5AndAbove = "5";
                        public const string Grade7AndAbove = "7";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Grade4AndAbove, "Grade 4 and above"),
                            new(Grade5AndAbove, "Grade 5 and above"),
                            new(Grade7AndAbove, "Grade 7 and above")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4EnglishLiterature.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks4Biology
        {
            public const string Key = "bio";
            public const string Name = "Biology";

            public static class Filters
            {
                public static class Grade
                {
                    public const string Key = $"{Ks4Biology.Key}-grade";
                    public const string Name = "Grade";

                    public static class Values
                    {
                        public const string Grade4AndAbove = "4";
                        public const string Grade5AndAbove = "5";
                        public const string Grade7AndAbove = "7";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Grade4AndAbove, "Grade 4 and above"),
                            new(Grade5AndAbove, "Grade 5 and above"),
                            new(Grade7AndAbove, "Grade 7 and above")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4Biology.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks4Chemistry
        {
            public const string Key = "chem";
            public const string Name = "Chemistry";

            public static class Filters
            {
                public static class Grade
                {
                    public const string Key = $"{Ks4Chemistry.Key}-grade";
                    public const string Name = "Grade";

                    public static class Values
                    {
                        public const string Grade4AndAbove = "4";
                        public const string Grade5AndAbove = "5";
                        public const string Grade7AndAbove = "7";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Grade4AndAbove, "Grade 4 and above"),
                            new(Grade5AndAbove, "Grade 5 and above"),
                            new(Grade7AndAbove, "Grade 7 and above")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4Chemistry.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }

        public static class Ks4Physics
        {
            public const string Key = "phys";
            public const string Name = "Physics";

            public static class Filters
            {
                public static class Grade
                {
                    public const string Key = $"{Ks4Physics.Key}-grade";
                    public const string Name = "Grade";

                    public static class Values
                    {
                        public const string Grade4AndAbove = "4";
                        public const string Grade5AndAbove = "5";
                        public const string Grade7AndAbove = "7";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Grade4AndAbove, "Grade 4 and above"),
                            new(Grade5AndAbove, "Grade 5 and above"),
                            new(Grade7AndAbove, "Grade 7 and above")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4Physics.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }

            }
        }

        public static class Ks4Maths
        {
            public const string Key = "maths";
            public const string Name = "Maths";

            public static class Filters
            {
                public static class Grade
                {
                    public const string Key = $"{Ks4Maths.Key}-grade";
                    public const string Name = "Grade";

                    public static class Values
                    {
                        public const string Grade4AndAbove = "4";
                        public const string Grade5AndAbove = "5";
                        public const string Grade7AndAbove = "7";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Grade4AndAbove, "Grade 4 and above"),
                            new(Grade5AndAbove, "Grade 5 and above"),
                            new(Grade7AndAbove, "Grade 7 and above")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4Maths.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }

            }
        }

        public static class Ks4CombinedScience
        {
            public const string Key = "comb-sci";
            public const string Name = "Combined science (double award)";

            public static class Filters
            {
                public static class Grade
                {
                    public const string Key = $"{Ks4CombinedScience.Key}-grade";
                    public const string Name = "Grade";

                    public static class Values
                    {
                        public const string Grade44AndAbove = "44";
                        public const string Grade55AndAbove = "55";
                        public const string Grade77AndAbove = "77";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(Grade44AndAbove, "Grade 4-4 and above"),
                            new(Grade55AndAbove, "Grade 5-5 and above"),
                            new(Grade77AndAbove, "Grade 7-7 and above")
                        ];
                    }
                }

                public static class PupilCharacteristic
                {
                    public const string Key = $"{Ks4CombinedScience.Key}-characteristic";
                    public const string Name = "Pupil characteristic";

                    public static class Values
                    {
                        public const string AllPupils = "tot";
                        public const string Boys = "boy";
                        public const string Girls = "grl";
                        public const string Disadvantaged = "dis";
                        public const string NonDisadvantaged = "ndi";
                        public const string Eal = "eal";
                        public const string NonMobile = "nmo";

                        public static readonly FilterValueDefinition[] AllValues = [
                            new(AllPupils, "All pupils"),
                            new(Boys, "Boys"),
                            new(Girls, "Girls"),
                            new(Disadvantaged, "Disadvantaged pupils"),
                            new(NonDisadvantaged, "Non-disadvantaged pupils"),
                            new(Eal, "English as an additional language"),
                            new(NonMobile, "Non-mobile pupils"),
                        ];
                    }
                }
            }
        }
    }

    public static class Absence
    {
        public const string Key = "absence";
        public const string Name = "Attendance";

        public static class Filters
        {
            public static class Type
            {
                public const string Key = $"{Absence.Key}-type";
                public const string Name = "Type of absence";

                public static class Values
                {
                    public const string Overall = "o";
                    public const string Persistent = "p";

                    public static readonly FilterValueDefinition[] AllValues = [
                        new(Overall, "Overall absence"),
                        new(Persistent, "Persistent absence")
                    ];
                }
            }

            public static class PupilCharacteristic
            {
                public const string Key = $"{Absence.Key}-characteristic";
                public const string Name = "Pupil characteristic";

                public static class Values
                {
                    public const string AllPupils = "tot";
                    public const string Boys = "boy";
                    public const string Girls = "grl";
                    public const string Fsm = "dis";
                    public const string NonFsm = "ndi";
                    public const string Eal = "eal";
                    public const string Efl = "efl";

                    public static readonly FilterValueDefinition[] AllValues = [
                        new(AllPupils, "All pupils"),
                        new(Boys, "Boys"),
                        new(Girls, "Girls"),
                        new(Fsm, "Ever 6 FSM pupils"),
                        new(NonFsm, "Non-Ever 6 FSM pupils"),
                        new(Eal, "English as an additional language"),
                        new(Efl, "English as a first language"),
                    ];
                }
            }
        }
    }

    public record FilterValueDefinition(string Value, string Name);
}
