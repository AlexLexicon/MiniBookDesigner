using Lexicom.ConsoleApp.Amenities;
using MiniBookDesigner;

const int PAGES_PER_SIGNATURE = 8;
const int MINIMUM_SIGNATURES_COUNT = 4;
const double SIGNATURE_THICKNESS = 0.046875;

Setup setup = Setup.AmericanPaperSize;

Console.ForegroundColor = ConsoleColor.White;
Consolex.WriteLine("Time to design a mini book!", ConsoleColor.Magenta);
Consolex.WriteLine();

Consolex.WriteLine("SETUP", ConsoleColor.DarkCyan);
Consolex.WriteLine();

double finalWidth = Consolex.ReadLineDouble("Final Width inches (decimal):", setup.FinalWidth);
double finalHeight = Consolex.ReadLineDouble("Final Height (decimal):", setup.FinalHeight);

string finalWidthInches = InchesConverter.ToInchesString(finalWidth);
string finalHeightInches = InchesConverter.ToInchesString(finalHeight);

int signaturesCount = 0;
int totalPages = 0;
bool complete = false;
while (!complete)
{
    totalPages = Consolex.ReadLineInteger("Total Pages (count):", new ReadLineSettings
    {
        InitalInput = setup.TotalPages.ToString(),
        InputColor = ConsoleColor.Yellow,
    });
    complete = totalPages % PAGES_PER_SIGNATURE == 0;
    if (!complete)
    {
        Consolex.WriteLine(("    Total pages must be a multiple of ", ConsoleColor.Red), (PAGES_PER_SIGNATURE, ConsoleColor.Yellow));
    }
    else
    {
        signaturesCount = totalPages / PAGES_PER_SIGNATURE;
        complete = signaturesCount >= MINIMUM_SIGNATURES_COUNT;
        if (!complete)
        {
            Consolex.WriteLine(("    Total Signatures (", ConsoleColor.Red), (signaturesCount, ConsoleColor.DarkCyan), (") must be at least ", ConsoleColor.Red), (MINIMUM_SIGNATURES_COUNT, ConsoleColor.DarkCyan));
        }
    }
}
Consolex.WriteLine();

Consolex.WriteLine("Final Dimensions: ' ", (finalWidthInches, ConsoleColor.Green), " x ", (finalHeightInches, ConsoleColor.DarkGreen), " ' inches");
Consolex.WriteLine("Total Pages: ", (totalPages, ConsoleColor.Blue));
Consolex.WriteLine();

Consolex.WriteLine("SIGNATURES", ConsoleColor.DarkCyan);
Consolex.WriteLine();

Consolex.WriteLine("Creating signatures: ", ("https://youtu.be/hAnTKmmMbXs?si=33Ue5np0A5dduBr1&t=220", ConsoleColor.Cyan));
Consolex.WriteLine();

double signatureWidth = finalWidth / 0.32352941176471;
double signatureHeight = finalHeight / 0.38636363636364;

string signatureWidthInches = InchesConverter.ToInchesString(signatureWidth);
string signatureHeightInches = InchesConverter.ToInchesString(signatureHeight);

double halfSignatureHeight = signatureHeight / 2;
string halfSignatureHeightInches = InchesConverter.ToInchesString(halfSignatureHeight);

double halfSignatureWidth = signatureWidth / 2;
string halfSignatureWidthInches = InchesConverter.ToInchesString(halfSignatureWidth);

double forthSignatureHeight = halfSignatureHeight / 2;
string forthSignatureHeightInches = InchesConverter.ToInchesString(forthSignatureHeight);

double foldedSignatureWidth = forthSignatureHeight;
string foldedSignatureWidthInches = InchesConverter.ToInchesString(foldedSignatureWidth);
double foldedSignatureHeight = halfSignatureWidth;
string foldedSignatureHeightInches = InchesConverter.ToInchesString(foldedSignatureHeight);

Consolex.WriteLine("Signature (", ($"x{signaturesCount}", ConsoleColor.Blue), ")");
Consolex.WriteLine(" 1. Start with a flat sheet of paper that is ' ", (signatureWidthInches, ConsoleColor.Green), " x ", (signatureHeightInches, ConsoleColor.DarkGreen), " '");
Consolex.WriteLine(" 2. Orientate the paper such that is is landscape to you.");
Consolex.WriteLine(" 3. Fold the paper in half from left to right such that you have a paper that is ' ", (halfSignatureHeightInches, ConsoleColor.Green), " x ", (signatureWidthInches, ConsoleColor.DarkGreen), " '");
Consolex.WriteLine(" 4. Use a bone folder or knife and cut the folded edge 80% of the way up the fold away from you.");
Consolex.WriteLine(" 5. Now turn the paper to the right such that the cut edge is along the top and the uncut 20% of that edge is at the top right corner of the paper.");
Consolex.WriteLine(" 6. Fold the paper in half again from left to right such that you have a paper that is ' ", (halfSignatureWidthInches, ConsoleColor.Green), " x ", (halfSignatureHeightInches, ConsoleColor.DarkGreen), " '");
Consolex.WriteLine(" 7. Like before use a bone folder or knife and cut the folded edge 80% of the way up the fold away from you.");
Consolex.WriteLine(" 8. Now turn the paper to the right such that the newly cut edge is along the top and the uncut 20% of that edge is at the top right corner of the paper.");
Consolex.WriteLine(" 9. Finally fold the paper in half one last time from left to right such that you have a paper that is ' ", (foldedSignatureWidthInches, ConsoleColor.Green), " x ", (foldedSignatureHeightInches, ConsoleColor.DarkGreen), " '");
Consolex.WriteLine();

Consolex.WriteLine("BINDING", ConsoleColor.DarkCyan);
Consolex.WriteLine();

Consolex.WriteLine("Creating binding: ", ("https://youtu.be/j-eC2AMQolg?si=EDBvHd41UxRmryWO&t=301", ConsoleColor.Cyan));
Consolex.WriteLine();

int lengthsOfThreadCount = setup.LengthsOfThreadCount;
double lengthOfThread = finalHeight * lengthsOfThreadCount;
string lengthOfThreadInches = InchesConverter.ToInchesString(lengthOfThread);

double threadInsertOffset = foldedSignatureHeight / setup.ThreadInsertOffset;
string threadInsertOffsetInches = InchesConverter.ToInchesString(threadInsertOffset);

Consolex.WriteLine("Binding");
Consolex.WriteLine(" 1. Thread a needle with some regular thread, about ' ", (lengthOfThreadInches, ConsoleColor.DarkGreen), " '  inches or about ", (lengthsOfThreadCount, ConsoleColor.DarkGreen), " x the height of your book.");
Consolex.WriteLine(" 2. Take the first signature and insert the needle along the back seam/fold about ' ", (threadInsertOffsetInches, ConsoleColor.DarkGreen), " ' inches from the bottom.");
Consolex.WriteLine(" 3. Pull the needle and thread through until there is a tail of about ' ", (finalHeightInches, ConsoleColor.DarkGreen), " ' inches coming out from the hole you just created.");
Consolex.WriteLine(" 4. Insert the needle through the front seam/fold about ' ", (threadInsertOffsetInches, ConsoleColor.DarkGreen), " ' inches from the top.");
Consolex.WriteLine(" 5. Pull the needle and thread through being sure not to pull the tail any futher.");
Consolex.WriteLine(" 6. Get another signature and place it on top of the current signature");
Consolex.WriteLine(" 7. On this new signature insert the needle along the back seam/fold about ' ", (threadInsertOffsetInches, ConsoleColor.DarkGreen), " ' inches from the top.");
Consolex.WriteLine(" 5. Pull the needle and thread through being sure not to pull the tail any futher.");
Consolex.WriteLine(" 6. Now insert the needle through the front seam/fold about ' ", (threadInsertOffsetInches, ConsoleColor.DarkGreen), " ' inches from the bottom.");
Consolex.WriteLine(" 7. Pull on the two ends such that the two signatures are aligned and together, then release the tension.");
Consolex.WriteLine(" 8. tie the tail and needle thread together right at their meeting two time.");
Consolex.WriteLine(" 9. take the next signature and place it on top of the current two signatures.");
Consolex.WriteLine("10. On this new signature insert the needle along the back seam/fold about ' ", (threadInsertOffsetInches, ConsoleColor.DarkGreen), " ' inches from the bottom.");
Consolex.WriteLine("11. Pull the needle and thread through.");
Consolex.WriteLine("12. Insert the needle through the front seam/fold about ' ", (threadInsertOffsetInches, ConsoleColor.DarkGreen), " ' inches from the top.");
Consolex.WriteLine("13. Now take the needle and go between the first two signatures and around the thread between them forming a loop.");
Consolex.WriteLine("14. take the next signature and place it on top of the current three signatures.");
Consolex.WriteLine("15. On this new signature insert the needle along the back seam/fold about ' ", (threadInsertOffsetInches, ConsoleColor.DarkGreen), " ' inches from the top.");
Consolex.WriteLine("16. Pull the needle and thread through.");
Consolex.WriteLine("17. Insert the needle through the front seam/fold about ' ", (threadInsertOffsetInches, ConsoleColor.DarkGreen), " ' inches from the bottom.");
Consolex.WriteLine("18. Now take the needle and go between the first two signatures and around the thread between them forming a loop.");
Consolex.WriteLine("19. Repreat steps 2-18 for the remaining signatures.");
Consolex.WriteLine("20. Assuming your thread is on the same end as the tail, (if not you will need another signature) loop through back along the spine and edge like you did in stp 18 until the needle end and tail are in the same signature going through each loop between signatures.");
Consolex.WriteLine("21. Tie the tail and needle ends toghether twice.");
Consolex.WriteLine("22. Repeat step 20 but in reverse to get your needle back to the last added signature");
Consolex.WriteLine("23. Once you reach the last signature re-enter the bottom hole and re-thread the signgature through to the top hole");
Consolex.WriteLine("22. Now repeat step 20 again but at this end of the signatures.");
Consolex.WriteLine("23. Once you reach the first signature re-enter the top hole and re-thread the signgature through to the bottom hole. The needle end and tail should now be in the same spot");
Consolex.WriteLine("24. Tie the two ends toether at least 3 times and cut off the excess thread");
Consolex.WriteLine();

double spinePaperOverflow = signatureWidth / 3;
string spinePaperOverflowInches = InchesConverter.ToInchesString(spinePaperOverflow);

double totalSignaturesThickness = SIGNATURE_THICKNESS * signaturesCount;
double spinePaperWidth = spinePaperOverflow + totalSignaturesThickness;
string spinePaperWidthInches = InchesConverter.ToInchesString(spinePaperWidth);

Consolex.WriteLine("Spine Bind");
Consolex.WriteLine(" 1. Start with a flat sheet of paper that is ' ", (spinePaperWidthInches, ConsoleColor.Green), " x ", (foldedSignatureHeightInches, ConsoleColor.DarkGreen), " ' inches");
Consolex.WriteLine(" 2. Glue the paper along the spine such that you glue only the ' ", (spinePaperOverflowInches, ConsoleColor.Green), " ' inches parts that lay flat along the face of the first and last signature.");
Consolex.WriteLine();

Consolex.WriteLine("TRIMMING", ConsoleColor.DarkCyan);
Consolex.WriteLine();

Consolex.WriteLine("Trimming");
Consolex.WriteLine(" 1. Attach a binder clip to the spine.");
Consolex.WriteLine(" 2. Using an exacto knife trim along the three edges not including the spine to trim the pages making everything uniform.");
Consolex.WriteLine(" 3. Cut loose any remiaing attached pages from within the signatures.");
Consolex.WriteLine();

Consolex.WriteLine("COVER", ConsoleColor.DarkCyan);
Consolex.WriteLine();

Consolex.WriteLine("Creating cover: ", ("https://youtu.be/kA2bjvOAzGw?si=SqtcWyw_Mm0PhO6g&t=176", ConsoleColor.Cyan));
Consolex.WriteLine();

double overflow = finalWidth / 7;
double coverPaperWidth = (finalWidth * 2) + (overflow * 2) + totalSignaturesThickness;
string coverPaperWidthInches = InchesConverter.ToInchesString(coverPaperWidth);

double coverPaperHeight = finalHeight + (overflow * 2);
string coverPaperHeightInches = InchesConverter.ToInchesString(coverPaperHeight);

Consolex.WriteLine("Cover");
Consolex.WriteLine(" 1. Start with a thicker cardstock material");
Consolex.WriteLine(" 2. Cut two peices from this material for the covers of the size ' ", (finalWidthInches, ConsoleColor.Green), " x ", (finalHeightInches, ConsoleColor.DarkGreen), " '");
Consolex.WriteLine(" 3. Then start with a pattern paper for the cover with a size of ' ", (coverPaperWidthInches, ConsoleColor.Green), " x ", (coverPaperHeightInches, ConsoleColor.DarkGreen), " '");
Consolex.WriteLine(" 4. Roughly align the two cover peices with a gap large enough for the spine of the signatures to fit loosly, there should be a uniform margin around the peices.");
Consolex.WriteLine(" 5. Glue one of the cover peices into place where it was roughly positioned");
Consolex.WriteLine(" 5. Apply glue two the other peice but then align it precisly using the spint of the signatures to make sure it has a loose fit");
Consolex.WriteLine(" 6. Cut the margin at the four corners to make such that the corners are right against the cover stock");
Consolex.WriteLine(" 7. Fold and glue the overflow magins from around the cover peices.");
Consolex.WriteLine(" 8. Optional details can now be added such as corner paper and spine paper.");
Consolex.WriteLine("        Spine: ", ("https://youtu.be/kA2bjvOAzGw?si=BqEIwfjrjcz9fU-U&t=323", ConsoleColor.Cyan));
Consolex.WriteLine("        Corners: ", ("https://youtu.be/kA2bjvOAzGw?si=0vvSXMAwNruHjKQh&t=384", ConsoleColor.Cyan));
Consolex.WriteLine();

Consolex.WriteLine("END PAGES", ConsoleColor.DarkCyan);
Consolex.WriteLine();

Consolex.WriteLine("Creating end pages: ", ("https://youtu.be/kA2bjvOAzGw?si=A5Qw8Rq2pu0DM_Yl&t=423", ConsoleColor.Cyan));
Consolex.WriteLine();

double fullEndPagesWidth = finalWidth * 2;
string fullEndPagesWidthInches = InchesConverter.ToInchesString(fullEndPagesWidth);

Consolex.WriteLine("End Pages");
Consolex.WriteLine(" 1. Start with a peice of paper that is at least ' ",(fullEndPagesWidthInches, ConsoleColor.Green)," ' inches wide and the same height as your trimmed signatures.");
Consolex.WriteLine(" 2. Lay your signatures on the back side of this paper and fold it over such that the you have the inside of the end pages formed.");
Consolex.WriteLine(" 3. Cut along where the folded peice lays ontop of the longer part behinth to form the first end pages.");
Consolex.WriteLine(" 4. Repeat steps 2 and 3 for the second end pages.");
Consolex.WriteLine(" 5. Glue the two end pages to the first and last signature.");
Consolex.WriteLine(" 6. Finally glue just the two end pages into the cover of the book.");
