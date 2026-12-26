import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.listing.Function;
import ghidra.program.model.address.Address;
import java.io.*;
import java.util.*;
public class DecompileIl2Cpp extends GhidraScript {
  public void run() throws Exception {
    String tsv = getScriptArgs()[0];
    String out = getScriptArgs()[1];
    List<String[]> rows = new ArrayList<>();
    BufferedReader br = new BufferedReader(new FileReader(tsv));
    String line;
    while ((line = br.readLine()) != null) rows.add(line.split("\t", 3));
    br.close();
    println("METHODS " + rows.size());
    DecompInterface di = new DecompInterface();
    di.openProgram(currentProgram);
    PrintWriter pw = new PrintWriter(new BufferedWriter(new FileWriter(out), 1<<20));
    int ok=0, fail=0, created=0;
    for (String[] r : rows) {
      long addr = Long.parseLong(r[0]);
      Address a = toAddr(addr);
      Function f = getFunctionAt(a);
      if (f == null) {
        try { f = createFunction(a, null); if (f != null) created++; } catch (Exception e) {}
      }
      pw.println("// ===== " + r[1] + " @ 0x" + Long.toHexString(addr) + " =====");
      pw.println("// " + r[2]);
      if (f == null) { pw.println("// NO FUNCTION"); fail++; continue; }
      DecompileResults res = di.decompileFunction(f, 30, monitor);
      if (res != null && res.getDecompiledFunction() != null) { pw.println(res.getDecompiledFunction().getC()); ok++; }
      else { pw.println("// DECOMPILE FAILED"); fail++; }
      if ((ok+fail) % 5000 == 0) { pw.flush(); println("PROGRESS ok=" + ok + " fail=" + fail); }
    }
    pw.close();
    println("DECOMPILED ok=" + ok + " fail=" + fail + " created=" + created);
  }
}
