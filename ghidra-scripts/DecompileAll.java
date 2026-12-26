import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionIterator;
import java.io.*;
public class DecompileAll extends GhidraScript {
  public void run() throws Exception {
    String out = getScriptArgs()[0];
    DecompInterface di = new DecompInterface();
    di.openProgram(currentProgram);
    PrintWriter pw = new PrintWriter(new BufferedWriter(new FileWriter(out)));
    int ok=0, fail=0;
    FunctionIterator it = currentProgram.getFunctionManager().getFunctions(true);
    while (it.hasNext()) {
      Function f = it.next();
      if (f.isExternal()) continue;
      DecompileResults r = di.decompileFunction(f, 60, monitor);
      pw.println("// ===== " + f.getName() + " @ " + f.getEntryPoint() + " =====");
      if (r != null && r.getDecompiledFunction() != null) { pw.println(r.getDecompiledFunction().getC()); ok++; }
      else { pw.println("// DECOMPILE FAILED"); fail++; }
    }
    pw.close();
    println("DECOMPILED ok=" + ok + " fail=" + fail);
  }
}
